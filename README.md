# 🛠️ Technical Service & Work Order Management

A desktop application built with **C#** and **Windows Forms (.NET)** to manage daily technical service operations, calculate repair costs in real time, organize customer queues, and track revenue statistics.

> 💡 *Note: I designed the user interface myself and developed the backend logic with AI assistance to build a structured, event-driven C# desktop application.*

---

## ✨ Key Features

- **💰 Dynamic Price Calculation:** Automatically updates the estimated cost as you change the service type, quantity (1–50), customer tier (`Individual`, `Corporate -10%`, `VIP -20%`), priority level (`Standard` or `Express`), and add-on services (`Data Backup`, `Screen Protector`).
- **📋 Work Order Management:** Add validated work orders, filter records instantly with live search, and sort active orders alphabetically (A–Z).
- **↩️ Undo Support:** Safely delete selected orders and restore the last removed record with one click.
- **🚶 Customer Queue System:** Manages waiting customers in first-in, first-out order, showing the next customer in line and the total waiting count.
- **📊 Daily Statistics & Target Report:** Calculates total orders, total revenue, average/min/max order amounts, high-value orders, and tracks progress toward a daily revenue target.
- **🛡️ Safe Exit Confirmation:** Asks for confirmation before closing the application if there are still active work orders in the list.

---

## 🧰 Technologies & Concepts Used

- **Language & Framework:** C#, .NET (Windows Forms)
- **Data Structures & Collections:**
  - `Array` & `Dictionary<TKey, TValue>` for service options and unit pricing
  - `List<T>` for managing order records and amounts
  - `Queue<T>` (FIFO) for customer waiting line management
  - `Stack<T>` (LIFO) for undoing deleted records
- **Data Querying:** `LINQ` (`Sum`, `Average`, `Max`, `Min`, `Count`)
- **Design Approach:** Event-driven programming, input validation (`TryParse`), and reusable helper methods

---
<img style="display: block;-webkit-user-select: none;margin: auto;cursor: zoom-in;background-color: hsl(0, 0%, 90%);transition: background-color 300ms;" src="https://github.com/yusuf-tufan/TechnicalServiceProject/blob/main/screenshots/1.png" width="400" height="200"><img style="display: block;-webkit-user-select: none;margin: auto;cursor: zoom-in;background-color: hsl(0, 0%, 90%);transition: background-color 300ms;" src="https://github.com/yusuf-tufan/TechnicalServiceProject/blob/main/screenshots/2.png" width="400" height="200">

