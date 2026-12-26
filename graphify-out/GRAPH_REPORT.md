# ALBARQ Integration Test Database Probe — Architecture & Knowledge Graph Report

- **Generated:** 2026-09-24T18:29:42Z
- **Version:** `1.0.0`
- **Architecture Pattern:** .NET 6 CLI Data Inspection Probe Utility
- **Total Nodes:** 5
- **Total Edges:** 5
- **Subsystem Groups:** 3

---

## 1. Executive Summary
High-speed .NET 6 CLI diagnostic and schema validation utility for testing and inspecting SQLite database records, stock quantities, weighted costs, and sales rates.

---

## 2. Subsystems & Component Communities

### 📦 Subsystem: CLI Entrypoint & Diagnostics
*Console harness executing automated SQLite queries.*

- **`Program.cs`** (`entrypoint`): Console probe entrypoint: opens SQLite DB, validates file existence, runs query. *(Path: `Program.cs`)*
- **`Probe.csproj`** (`project_config`): .NET 6 SDK configuration referencing Microsoft.Data.Sqlite 6.0.22. *(Path: `Probe.csproj`)*

### 📦 Subsystem: Microsoft.Data.Sqlite Engine
*Underlying ADO.NET connection and query execution provider.*

- **`Microsoft.Data.Sqlite`** (`ado_driver`): Direct ADO.NET driver executing low-overhead SQL commands. *(Path: `Microsoft.Data.Sqlite.dll`)*
- **`Items Valuation Query`** (`sql_query`): SQL SELECT query inspecting SKU, stock quantity, weighted cost, and sale rate. *(Path: `Program.cs#L14`)*

### 📦 Subsystem: Integration Test Database
*Target test database storing items and valuation state.*

- **`albarq_integration_test.db`** (`database_file`): Integration test SQLite database subject to probe analysis. *(Path: `tmp/albarq_integration_test.db`)*

---

## 3. Communication Protocols & Edge Relationships

- **`probe_entry`** ➜ **`csproj_cfg`**: Target: net6.0 *(Protocol: `MSBuild`)*
- **`probe_entry`** ➜ **`sqlite_conn`**: new SqliteConnection() *(Protocol: `C# Call`)*
- **`sqlite_conn`** ➜ **`test_db`**: conn.Open() *(Protocol: `File Lock`)*
- **`sqlite_conn`** ➜ **`items_query`**: CreateCommand() *(Protocol: `SQLite SQL`)*
- **`items_query`** ➜ **`probe_entry`**: ExecuteReader() *(Protocol: `Data Stream`)*

---

## 4. End-to-End Data & Lifecycle Flows

### 🔄 Integration Stock Valuation Inspection
- 1. Probe executable launched with target test DB path
- 2. File existence checked; size measured and printed
- 3. SQLite connection opened with exclusive read-only locks
- 4. Query retrieves SKU inventory counts and calculated weighted costs
- 5. Formatted valuation diagnostics streamed to terminal standard output
