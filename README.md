# Simple Customer Management Dashboard

A modular Windows Forms application for managing customer records through a simple and structured desktop interface.

## Overview

This project demonstrates a structured approach to building desktop applications using C# and Windows Forms.

The application provides a customer management dashboard where records can be organized into Active and Inactive categories. Users can add new customers, remove existing records, and change their status through a straightforward interface.

The implementation emphasizes code organization, reusable methods, event-driven programming, and separation of UI construction from application logic.

<img width="960" height="504" alt="Screenshot 2026-12-23 111938" src="https://github.com/user-attachments/assets/174f151a-4188-4acd-9812-50565d9bf360" />

<img width="775" height="476" alt="Screenshot 2026-12-23 112000" src="https://github.com/user-attachments/assets/bafa0f56-b100-4c5f-aaf8-9f0839c2a7f6" />



## Features

- **Customer Management:** Add and remove customer records.
- **Status Management:** Move customers between Active and Inactive categories.
- **Tab-Based Navigation:** Organize customers using separate tabs.
- **Context Menu:** Access customer operations through right-click actions.
- **Customer Registration:** Use a dedicated form to enter customer information.
- **Dynamic UI:** Build and configure interface components programmatically.

## Approach & Structure

The application follows a modular implementation approach, breaking the functionality into small, focused methods.

### 1. UI Construction

The interface is built programmatically using dedicated methods and reusable Windows Forms controls.

- `BuildUI()` handles the creation and configuration of the interface.
- Separate panels organize the title, navigation, and action buttons.
- `TabControl` and `ListView` provide structured customer presentation.

### 2. Customer Operations

Each operation is encapsulated in a dedicated method to avoid duplicating logic between different UI events.

| Method | Responsibility |
|---|---|
| `AddCustomerToListView()` | Adds a customer to the appropriate list. |
| `RemoveCustomer()` | Removes selected customer records. |
| `MoveCustomer()` | Changes customer status and updates the corresponding list. |
| `PerformAddCustomerAction()` | Coordinates the customer registration process. |
| `PerformRemoveCustomer()` | Handles removal from the selected tab. |
| `PerformMoveAction()` | Determines which customer list should be updated. |
| `CheckBeforeAdding()` | Validates customer information before adding it. |

### 3. Event-Driven Programming

Button clicks and context menu actions are connected to shared methods.

This approach keeps event handlers lightweight and centralizes the actual operations, making the code easier to maintain and extend.

### 4. Design Principles

The implementation focuses on:

- **Divide and Conquer:** Break complex operations into smaller tasks.
- **Code Reusability:** Reuse the same methods across multiple events.
- **Readability:** Use descriptive method names and organized code sections.
- **Maintainability:** Keep UI construction and customer operations organized.
- **Complexity Control:** Avoid unnecessary duplication and keep methods focused on one responsibility.

## Key Outcomes

- Implemented a customer management interface using Windows Forms.
- Applied programmatic UI construction instead of relying entirely on the visual designer.
- Practiced working with `TabControl`, `ListView`, `ContextMenuStrip`, and other Windows Forms controls.
- Implemented reusable operations for managing customer records.
- Applied event-driven programming to connect interface interactions with application logic.
- Improved code organization through small, independent methods.

## Technologies

- C#
- .NET Framework
- Windows Forms
- Visual Studio

## What This Is Not

- Not a database-backed customer management system.
- Not a complete enterprise CRM solution.
- Not an application implementing authentication or user permissions.

The current implementation focuses on the desktop interface, customer operations, and code organization. Customer records are maintained in memory rather than persisted in a database.

---

**Focus:** Clean Code · Modularity · Reusability · Maintainability · Windows Forms
