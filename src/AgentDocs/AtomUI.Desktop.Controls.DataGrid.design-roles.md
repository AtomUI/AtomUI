# AtomUI.Desktop.Controls.DataGrid

## DataGrid (DataGridToken)

### body.cell

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| TableFontSize | cell.fontSize | SizeType=Large | DIP | FontSize | [SizeType=Large] |
| TableFontSizeMiddle | cell.fontSize | SizeType=Middle | DIP | FontSize | [SizeType=Middle] |
| TableFontSizeSmall | cell.fontSize | SizeType=Small | DIP | FontSize | [SizeType=Small] |
| TablePadding | cell.padding | SizeType=Large | DIP | Padding | [SizeType=Large] |
| TablePaddingMiddle | cell.padding | SizeType=Middle | DIP | Padding | [SizeType=Middle] |
| TablePaddingSmall | cell.padding | SizeType=Small | DIP | Padding | [SizeType=Small] |

### body.row

| Token | Role | State | Setter | Style state |
| --- | --- | --- | --- | --- |
|  | SelectedRow.background | hover | Background | SelectedHover |
|  | SelectedRow.background | rest | Background | Selected |
|  | SelectedRow.foreground | hover | Foreground | SelectedHover |
|  | SelectedRow.foreground | rest | Foreground | Selected |
| TableRowHoverBg | row.background | hover | Background | Hover |
| TableBg | row.background | rest | Background | Rest |

### footer

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| TableFooterBg | footer.background |  |  |  |  |
| TableFontSize | footer.fontSize | SizeType=Large | DIP | FontSize | [SizeType=Large] |
| TableFontSizeMiddle | footer.fontSize | SizeType=Middle | DIP | FontSize | [SizeType=Middle] |
| TableFontSizeSmall | footer.fontSize | SizeType=Small | DIP | FontSize | [SizeType=Small] |
| TableFooterTextColor | footer.foreground |  |  |  |  |
| TablePadding | footer.padding | SizeType=Large | DIP | Padding | [SizeType=Large] |
| TablePaddingMiddle | footer.padding | SizeType=Middle | DIP | Padding | [SizeType=Middle] |
| TablePaddingSmall | footer.padding | SizeType=Small | DIP | Padding | [SizeType=Small] |

### header.cell

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| TableFontSize | header.fontSize | SizeType=Large | DIP | FontSize | [SizeType=Large] |
| TableFontSizeMiddle | header.fontSize | SizeType=Middle | DIP | FontSize | [SizeType=Middle] |
| TableFontSizeSmall | header.fontSize | SizeType=Small | DIP | FontSize | [SizeType=Small] |
| TableHeaderTextColor | header.foreground |  |  |  |  |
| TablePadding | header.padding | SizeType=Large | DIP | Padding | [SizeType=Large] |
| TablePaddingMiddle | header.padding | SizeType=Middle | DIP | Padding | [SizeType=Middle] |
| TablePaddingSmall | header.padding | SizeType=Small | DIP | Padding | [SizeType=Small] |

### header.wrapper

| Token | Role |
| --- | --- |
| TableHeaderBg | header.background |

### pagination.root

| Token | Role | State | Unit | Setter | Owner condition |
| --- | --- | --- | --- | --- | --- |
| PaginationMargin | pagination.margin | SizeType=Large | DIP | Margin | [SizeType=Large] |
| PaginationMargin | pagination.margin | SizeType=Middle | DIP | Margin | [SizeType=Middle] |
| PaginationMarginSM | pagination.margin | SizeType=Small | DIP | Margin | [SizeType=Small] |

### section

| Token | Role | Unit |
| --- | --- | --- |
| TableRadius | section.radius | DIP |
