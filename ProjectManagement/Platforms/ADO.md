ADO
===
🔙 [MENU README](../../README.md)

# Work Item Types
![](./_src/ADO.png)
> Source : [Track work with user stories, issues, bugs, features, and epic](https://learn.microsoft.com/en-us/azure/devops/boards/work-items/about-work-items?view=azure-devops&tabs=agile-process)
```
Epic       -> 一個大範圍的業務目標，通常橫跨數個 Sprint / Release
Feature    -> 達成 Epic 底下的一個功能模組
User Story -> 站在使用者角度描述的最小可交付需求
```

# 倉儲管理系統 (Warehouse Management System)

- Epic
  ```
  建立倉儲管理系統 (WMS)：讓倉庫人員能透過系統管理商品的入庫、庫存、出庫與盤點，取代人工紙本作業。
  ```
  - Feature 1：入庫管理 (Inbound)
    ```
    User Story 1：身為倉管人員，我想要掃描商品條碼建立入庫單，以便快速記錄到貨商品與數量。
    User Story 2：身為倉管人員，我想要在入庫時指定儲位（棚位/貨架），以便系統自動更新庫存位置。
    User Story 3：身為採購人員，我想要查看入庫單與採購單的差異，以便確認到貨數量是否正確。
    ```
  - Feature 2：庫存管理 (Inventory Management)
    ```
    User Story 1：身為倉管人員，我想要即時查詢任一商品的庫存數量與儲位，以便快速找到商品。
    User Story 2：身為倉管主管，我想要設定安全庫存量，以便系統在庫存過低時自動發出警示。
    User Story 3：身為倉管人員，我想要將商品從一個儲位移動到另一個儲位，以便系統同步更新庫存位置。
    ```
  - Feature 3：出庫管理 (Outbound)
    ```
    User Story 1：身為倉管人員，我想要依據訂單產生揀貨單，以便照揀貨路徑快速找到商品。
    User Story 2：身為倉管人員，我想要在出庫時掃描條碼核對商品與數量，以便避免出貨錯誤。
    User Story 3：身為客服人員，我想要查詢訂單的出貨狀態，以便回覆客戶貨物進度。
    ```
  - Feature 4：盤點管理 (Stock Take)
    ```
    User Story 1：身為倉管主管，我想要建立定期盤點任務，以便定期核對系統庫存與實際庫存。
    User Story 2：身為倉管人員，我想要在盤點時回報系統庫存與實際數量的差異，以便系統產生調整單。
    ```


# Reference
https://huier23.medium.com/azure-devops-service-%E7%9A%84%E5%B0%88%E6%A1%88%E7%AE%A1%E7%90%86%E5%AF%A6%E4%BD%9C-boards-%E5%9F%BA%E7%A4%8E%E7%AF%87-c36d4f8906c9
https://huier23.medium.com/azure-devops-service-%E7%9A%84%E5%B0%88%E6%A1%88%E7%AE%A1%E7%90%86%E5%AF%A6%E4%BD%9C-boards-%E5%AE%A2%E8%A3%BD%E7%AF%87-5e903d802499