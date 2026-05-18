# BookListView 圖書管理程式

## 專案簡介

本專案是「視窗程式設計 (II)」的 ListView 清單檢視控制項練習，使用 C# Windows Forms 製作圖書管理程式。程式可用不同模式顯示書籍清單，並透過雙擊書籍加入借書清單。

## 功能介紹

- 使用 `ListView` 顯示書名、作者、類別與書籍封面。
- 支援五種檢視方式：大圖示、詳細資料、小圖示、清單、大圖示加詳細資料。
- 使用 `ImageList` 顯示大圖示與小圖示。
- 使用者雙擊書籍時會跳出確認視窗，按「是」後加入借書清單。
- 若同一本書已在借書清單中，會提示已借閱，避免重複加入。

## 執行方式

1. 使用 Visual Studio 開啟 `BookListView.sln`。
2. 確認專案目標框架為 `.NET Framework 4.7.2`。
3. 按下 `F5` 或點選「開始」執行程式。

## 操作畫面截圖

### 大圖示模式

![大圖示模式](./screenshots/screenshot_large_icon.png)

### 詳細資料模式

![詳細資料模式](./screenshots/screenshot_details.png)

## 主要程式設計重點

- `lvwBooks.Columns.Add()`：新增「書名」、「作者」、「類別」三個欄位。
- `ListViewItem.SubItems.Add()`：加入作者與類別等子項目資料。
- `BeginUpdate()` / `EndUpdate()`：大量加入資料時避免畫面閃爍。
- `cmbView_SelectedIndexChanged`：依下拉選單切換 ListView 的 `View` 模式。
- `lvwBooks_ItemActivate`：透過雙擊啟動書籍項目並詢問是否借閱。

## 建議 Commit History

GitHub 上建議至少保留數個具語意的 commit，例如：

```text
Add Windows Forms project structure
Add ListView book data and ImageList resources
Implement view mode switching
Implement book borrow confirmation
Add README and screenshots
```

## 作者

- 姓名：石秉璿
- 學號：1121427
