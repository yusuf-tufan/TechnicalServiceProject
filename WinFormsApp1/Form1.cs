using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // Hizmet seçenekleri ve birim fiyatları
        private readonly string[] serviceArray =
        {
            "Ekran Değişimi",
            "Batarya Değişimi",
            "Yazılım / Format",
            "Anakart Tamiri",
            "Bakım / Temizlik"
        };

        private Dictionary<string, decimal> servicePrices = new Dictionary<string, decimal>();

        // İş emirleri ve tutarları (paralel listeler)
        private List<string> ordersList = new List<string>();
        private List<decimal> orderAmountsList = new List<decimal>();

        // Müşteri bekleme sırası ve geri alma geçmişi
        private Queue<string> customerQueue = new Queue<string>();
        private Stack<string> undoOrderStack = new Stack<string>();
        private Stack<decimal> undoAmountStack = new Stack<decimal>();

        public Form1()
        {
            InitializeComponent();
        }

        // Açılışta hizmet fiyatlarını ve varsayılan form seçimlerini yükler
        private void Form1_Load(object sender, EventArgs e)
        {
            servicePrices.Add("Ekran Değişimi", 600m);
            servicePrices.Add("Batarya Değişimi", 350m);
            servicePrices.Add("Yazılım / Format", 250m);
            servicePrices.Add("Anakart Tamiri", 1200m);
            servicePrices.Add("Bakım / Temizlik", 200m);

            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.Items.AddRange(serviceArray);
            cmbService.SelectedIndex = 0;

            cmbCustomerType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomerType.Items.AddRange(new object[] { "Bireysel", "Kurumsal", "VIP" });
            cmbCustomerType.SelectedIndex = 0;

            rdoStandard.Checked = true;
            txtQuantity.Text = "1";
            btnUndoDelete.Enabled = false;

            UpdateQueueLabels();
            UpdatePreviewTotal();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            txtCustomer.Focus();
        }

        // Aktif kayıt varken program kapatılırsa kullanıcıdan onay alır
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ordersList.Count > 0)
            {
                DialogResult result = MessageBox.Show(
                    "Listede aktif iş emirleri bulunuyor. Çıkmak istediğinize emin misiniz?",
                    "Çıkış Onayı",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private decimal GetSelectedServiceBasePrice()
        {
            if (cmbService.SelectedIndex == -1)
                return 0m;

            string selectedService = cmbService.SelectedItem?.ToString() ?? "";

            if (servicePrices.ContainsKey(selectedService))
                return servicePrices[selectedService];

            return 0m;
        }

        private decimal GetDiscountRate()
        {
            string customerType = cmbCustomerType.SelectedItem?.ToString() ?? "Bireysel";

            return customerType switch
            {
                "Kurumsal" => 0.10m,
                "VIP" => 0.20m,
                _ => 0.00m
            };
        }

        // Seçili hizmet, öncelik, ek hizmetler ve indirime göre net tutarı hesaplar
        private decimal CalculateOrderTotal(int quantity)
        {
            decimal basePrice = GetSelectedServiceBasePrice();
            decimal subTotal = basePrice * quantity;

            if (rdoExpress.Checked)
            {
                subTotal += 150m;
            }

            if (chkBackup.Checked)
            {
                subTotal += 80m;
            }
            if (chkGlass.Checked)
            {
                subTotal += 50m;
            }

            decimal discountRate = GetDiscountRate();
            decimal finalTotal = subTotal - (subTotal * discountRate);

            return finalTotal;
        }

        // Formdaki seçimler değiştikçe tahmini tutarı anlık günceller
        private void UpdatePreviewTotal()
        {
            if (cmbService.SelectedIndex == -1 || cmbCustomerType.SelectedIndex == -1)
            {
                lblPreviewTotal.Text = "Tahmini Tutar: 0,00 TL";
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 1 || quantity > 50)
            {
                lblPreviewTotal.Text = "Tahmini Tutar: Geçersiz Adet (1-50)";
                return;
            }

            decimal total = CalculateOrderTotal(quantity);
            lblPreviewTotal.Text = $"Tahmini Tutar: {total:F2} TL";
        }

        private void PreviewInput_Changed(object sender, EventArgs e)
        {
            UpdatePreviewTotal();
        }

        // Girdileri doğrulayıp yeni iş emrini listeye ve müşteri kuyruğuna ekler
        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            string customerName = txtCustomer.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerName))
            {
                MessageBox.Show("Lütfen müşteri adını giriniz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomer.Focus();
                return;
            }

            if (cmbService.SelectedIndex == -1 || cmbCustomerType.SelectedIndex == -1)
            {
                MessageBox.Show("Lütfen hizmet türü ve müşteri tipini seçiniz.", "Eksik Seçim");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 1 || quantity > 50)
            {
                MessageBox.Show("Parça/işlem adedi 1 ile 50 arasında tam sayı olmalıdır.", "Hatalı Adet");
                txtQuantity.Focus();
                return;
            }

            string serviceName = cmbService.SelectedItem.ToString();
            string priorityLabel = rdoExpress.Checked ? "Acil" : "Standart";
            decimal totalAmount = CalculateOrderTotal(quantity);

            string orderSummary = $"{customerName} | {serviceName} x{quantity} ({priorityLabel}) - {totalAmount:F2} TL";

            ordersList.Add(orderSummary);
            orderAmountsList.Add(totalAmount);
            customerQueue.Enqueue(customerName);

            RefreshOrderList();
            UpdateQueueLabels();

            txtCustomer.Clear();
            txtQuantity.Text = "1";
            rdoStandard.Checked = true;
            chkBackup.Checked = false;
            chkGlass.Checked = false;
            txtCustomer.Focus();
        }

        // İş emirlerini arama filtresine göre ListBox'a yansıtır
        private void RefreshOrderList()
        {
            string searchKey = txtSearch.Text.Trim().ToLower();
            lstOrders.Items.Clear();

            foreach (string order in ordersList)
            {
                if (string.IsNullOrEmpty(searchKey) || order.ToLower().Contains(searchKey))
                {
                    lstOrders.Items.Add(order);
                }
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshOrderList();
        }

        // Seçili kaydı siler ve geri alabilmek için Stack'e kaydeder
        private void btnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (lstOrders.SelectedItem == null)
            {
                MessageBox.Show("Lütfen listeden silinecek bir iş emri seçiniz.", "Seçim Yok");
                return;
            }

            // Arama aktifken indeks kaymasını önlemek için metin üzerinden gerçek indeksi bulur
            string selectedText = lstOrders.SelectedItem.ToString();
            int realIndex = ordersList.IndexOf(selectedText);

            if (realIndex != -1)
            {
                undoOrderStack.Push(ordersList[realIndex]);
                undoAmountStack.Push(orderAmountsList[realIndex]);
                btnUndoDelete.Enabled = true;

                ordersList.RemoveAt(realIndex);
                orderAmountsList.RemoveAt(realIndex);
                RefreshOrderList();
            }
        }

        // Son silinen iş emrini geri yükler
        private void btnUndoDelete_Click(object sender, EventArgs e)
        {
            if (undoOrderStack.Count == 0)
            {
                MessageBox.Show("Geri alınacak silinmiş bir kayıt bulunmuyor.", "Bilgi");
                btnUndoDelete.Enabled = false;
                return;
            }

            string restoredOrder = undoOrderStack.Pop();
            decimal restoredAmount = undoAmountStack.Pop();

            ordersList.Add(restoredOrder);
            orderAmountsList.Add(restoredAmount);

            btnUndoDelete.Enabled = undoOrderStack.Count > 0;
            RefreshOrderList();
        }

        // Kayıtları alfabetik sıralar ve tutar listesini yeni sıraya göre günceller
        private void btnSortOrders_Click(object sender, EventArgs e)
        {
            if (ordersList.Count < 2)
                return;

            ordersList.Sort();

            orderAmountsList.Clear();
            foreach (string item in ordersList)
            {
                int dashIndex = item.LastIndexOf("- ");
                if (dashIndex != -1)
                {
                    string amountText = item.Substring(dashIndex + 2).Replace(" TL", "");
                    if (decimal.TryParse(amountText, out decimal parsedAmount))
                    {
                        orderAmountsList.Add(parsedAmount);
                    }
                }
            }

            RefreshOrderList();
        }

        private void UpdateQueueLabels()
        {
            lblQueueCount.Text = $"Bekleyen Sayısı: {customerQueue.Count} kişi";

            if (customerQueue.Count > 0)
            {
                lblNextCustomer.Text = $"Sıradaki Müşteri: {customerQueue.Peek()}";
            }
            else
            {
                lblNextCustomer.Text = "Sıradaki Müşteri: -";
            }
        }

        // Kuyruktaki ilk müşteriyi çağırır
        private void btnCallNext_Click(object sender, EventArgs e)
        {
            if (customerQueue.Count == 0)
            {
                MessageBox.Show("Sırada bekleyen müşteri bulunmamaktadır.", "Kuyruk Boş");
                return;
            }

            string calledCustomer = customerQueue.Dequeue();
            UpdateQueueLabels();

            MessageBox.Show($"{calledCustomer} isimli müşteri servis bankosuna çağrıldı.", "Müşteri Çağrısı");
        }

        // Gün sonu istatistiklerini ve 2.000 TL kasa hedefi analizini hesaplar
        private void btnCalculateStats_Click(object sender, EventArgs e)
        {
            if (orderAmountsList.Count == 0)
            {
                lblStats.Text = "Henüz hesaplanacak iş emri kaydı yok.";
                return;
            }

            int totalCount = orderAmountsList.Count;
            decimal totalRevenue = orderAmountsList.Sum();
            decimal averageAmount = orderAmountsList.Average();
            decimal maxAmount = orderAmountsList.Max();
            decimal minAmount = orderAmountsList.Min();
            int highValueCount = orderAmountsList.Count(amount => amount >= 500m);

            string performanceLevel;
            if (totalRevenue >= 3000m)
                performanceLevel = "Mükemmel Ciro";
            else if (totalRevenue >= 1500m)
                performanceLevel = "İyi Ciro";
            else
                performanceLevel = "Geliştirilmeli";

            // 2.000 TL hedefe kaçıncı işlemde ulaşıldığını bulur
            decimal dailyTarget = 2000m;
            decimal runningTotal = 0m;
            int processedOrders = 0;
            int index = 0;
            bool targetReached = false;

            while (index < orderAmountsList.Count)
            {
                decimal currentAmount = orderAmountsList[index];
                index++;

                if (currentAmount <= 0m)
                    continue;

                runningTotal += currentAmount;
                processedOrders++;

                if (runningTotal >= dailyTarget)
                {
                    targetReached = true;
                    break;
                }
            }

            string targetInfo = targetReached
                ? $"2.000 TL hedefe {processedOrders}. işlemde ulaşıldı."
                : $"2.000 TL hedefe ulaşılamadı (Kalan: {dailyTarget - runningTotal:F2} TL).";

            lblStats.Text =
                $"Toplam Kayıt: {totalCount}\n" +
                $"Toplam Ciro: {totalRevenue:F2} TL\n" +
                $"Ortalama Tutar: {averageAmount:F2} TL\n" +
                $"En Yüksek İşlem: {maxAmount:F2} TL\n" +
                $"En Düşük İşlem: {minAmount:F2} TL\n" +
                $"500 TL Üzeri İşlem: {highValueCount} adet\n" +
                $"Gün Durumu: {performanceLevel}\n" +
                $"Hedef Analizi: {targetInfo}";
        }
    }
}