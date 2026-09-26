# 🏦 Bank System - Banking Management Application

A secure and structured banking management system designed to handle core financial operations, currency conversions, client accounts, and user access permissions.

## 🚀 Key Features

* 💼 **Account Management:** Handle client accounts, transactions, deposits, withdrawals, and balances.
* 💱 **Currency Exchange:** Manage multi-currency listings, rates, and conversions.
* 👥 **User & Access Control:** Secure user authentication and role-based operational permissions.
* 🏛️ **Multi-Tier Architecture:** Clean separation of concerns across business logic and data access layers.

---

## 🛠️ Tech Stack

* **Language:** C#
* **Framework:** .NET / Windows Forms / Console (Desktop Environment)
* **Architecture:** Multi-Tier Architecture (Business Layers, Data Access Layers, System UI)
* **Database:** SQL Server / File-based data integration

---

## 📂 Project Structure

The project is organized into modular layers:
* **Business Layers:** Encapsulates business logic for currencies, users, and core banking rules (`BusinessLayer`, `BusinessCurrencyLayer`, `BusinessUserLayer`).
* **Data Access Layers:** Manages database interactions and queries (`DataAccessLayer`, `DataCurrencyLayer`, `UserDataAccessLayer`).
* **System UI:** The primary application interface (`SystemBank`).

---

## ⚙️ Getting Started

### Prerequisites
* Visual Studio
* .NET SDK / .NET Framework

### Running the Project
1. Clone the repository:
   ```bash
   git clone [https://github.com/AmerAusta/Bank_System.git](https://github.com/AmerAusta/Bank_System.git)
