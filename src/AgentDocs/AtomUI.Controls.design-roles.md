# AtomUI.Controls

## Avatar (AvatarToken)

### frame

| Token | Role | State | Setter | Owner condition |
| --- | --- | --- | --- | --- |
| AvatarBg | frame.background | noImage | Background | :not(:loaded) |

### icon

| Token | Role | State | Unit | Setter | Paired setter | Owner condition | Part condition |
| --- | --- | --- | --- | --- | --- | --- | --- |
| AvatarIconSizeLG | icon.size | preset.SizeType=Large | DIP | Width | Height | [SizeType=Large][Size=NaN][IconSize=NaN] | [IsVisible=True] |
| AvatarIconSize | icon.size | preset.SizeType=Middle | DIP | Width | Height | [SizeType=Middle][Size=NaN][IconSize=NaN] | [IsVisible=True] |
| AvatarIconSizeSM | icon.size | preset.SizeType=Small | DIP | Width | Height | [SizeType=Small][Size=NaN][IconSize=NaN] | [IsVisible=True] |

### text

| Token | Role | State | Setter | Owner condition | Part condition |
| --- | --- | --- | --- | --- | --- |
| AvatarColor | text.foreground | textVisible | Foreground | :not(:loaded) | [IsVisible=True] |
