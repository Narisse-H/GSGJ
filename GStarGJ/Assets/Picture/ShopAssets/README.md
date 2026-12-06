# ShopAssets · 商店 / 顾客素材精选（Modern Interiors 16×16）

从 `Assets/Picture` 下的 Modern Interiors（LimeZu）素材包里，挑出适合「商店经营 / 店铺场景」玩法的素材，
按 **16×16 版本**集中复制到这里，方便直接拖进场景。共 **127 张 PNG（约 2 MB）**，原文件未改动，均为复制件。

> 目录名 `ShopAssets` 是本次新建的英文文件夹，位于 `Assets/Picture/ShopAssets`。

---

## 一、目录一览

| 文件夹 | 数量 | 用途 |
|---|---|---|
| `1_Store_Tilesets` | 4 | 店铺主题整图（一张 = 一个主题的全套物件） |
| `2_Store_Animated_Props` | 27 | 商店动画道具（冷柜、烤箱、收银传送带、监控…） |
| `3_Shopping_Carts` | 48 | 购物车（3 色 × 空/满 3 档 × 4 方向 + 总览图） |
| `4_Customers` | 40 | 顾客：20 个现成角色 + 19 个推购物车动画 + 布局指南 |
| `5_Shopkeeper_Staff` | 4 | 店员 / 收银员动画（含对话框版本） |
| `6_Ready_Made_Shop` | 4 | 现成的冰淇淋店房间设计（3 图层 + 预览） |

`_Manifest.csv` 列出了全部文件的宽高，方便核对。

---

## 二、各文件夹明细

### 1_Store_Tilesets —— 店铺主题图集

| 文件 | 尺寸 | 内容 |
|---|---|---|
| `Grocery_Store_16x16.png` | 256×1248 | 超市 / 杂货店全套：货架、冷柜、果蔬生鲜、熟食与肉铺、收银台、价签、花架、购物车… |
| `Clothing_Store_16x16.png` | 256×1072 | 服装店全套：衣架、模特、鞋帽、收银机、试衣间帘、促销牌、首饰柜 |
| `Ice_Cream_Shop_16x16.png` | 256×272 | 冰淇淋店：展示冰柜、甜筒架、配料、桌椅、菜单牌 |
| `Generic_Furniture_16x16.png` | 256×1248 | 通用：墙体 / 地板 / 门窗 / 柜台 / 货架 / 桌椅，用来补店面结构 |

### 2_Store_Animated_Props —— 动画道具（多帧横排，按 16px 网格切）

| 文件 | 用途 |
|---|---|
| `Grocery_Bakery_Industrial_Fridge_Both / _Left / _Right_16x16.png` | 面包房工业冷柜，门开合 |
| `Grocery_Bakery_Industrial_Oven_Up / _Down_16x16.png` | 面包房工业烤箱，烤制动画 |
| `Grocery_Butchershop_Carcass_16x16.png` / `_Stale_16x16.png` | 肉铺吊肉，新鲜 / 变质两版 |
| `Grocery_Butchershop_Cool_Room_Door_16x16.png` | 肉铺冷库门 |
| `Grocery_Checkout_Roller_16x16.png` | 收银台传送带（结账区核心） |
| `Grocery_Fridge2_Glass_Left / _Right_16x16.png`、`Grocery_Fridge_Glass_Both / _Left / _Right_16x16.png` | 玻璃门冷柜，补货 / 取货 |
| `Grocery_Ticket_Machine_16x16.png` | 取号机（排队 / 叫号玩法） |
| `Clothing_Store_Advertising_Monitor_16x16.png` | 服装店广告屏（促销 / 氛围） |
| `Fridge_16x16.png`、`Fridge_Grey_16x16.png`、`Fridge_Grey_Vertical_L/R_16x16.png`、`Fridge_White_Vertical_L/R_16x16.png` | 普通冰箱 / 立式冰柜，可放小店后厨或货架旁 |
| `Canteen_Counter_16x16.png` | 餐饮 / 食堂柜台（店内咖啡角） |
| `Security_Camera_Left / _Right / _Wall_Left / _Wall_Right_16x16.png` | 监控摄像头（防盗玩法） |

### 3_Shopping_Carts —— 购物车

- `_Shopping_Carts_Overview_16x16.png`：全部购物车总览图，选型用。
- 47 张单件：`Shopping_Cart_{Blue|Green|Red}_{Empty|Full1|Full2|Full3}_{Down|Left|Right|Up}_16x16.png`
  - 3 种颜色 × 4 档载量（空 / 满 1 / 满 2 / 满 3）× 4 个方向。
  - 原包里「绿色-满1-向左」只有 gif 预览、没有 PNG，因此这里少这 1 张。

### 4_Customers —— 顾客

| 子项 | 数量 | 说明 |
|---|---|---|
| `Premade/` | 20 | `Premade_Character_01~20.png`（896×656 整张角色表），含待机、行走、坐、看手机、睡觉、推购物车、捡东西、送礼、搬运、受击等动作，一张表就是一个顾客 |
| `Shopping_Cart/` | 19 | 「推购物车」动画，每个 24 帧（768×32）：Adam、Alex、Amelia、Ash、Bob、Bouncer、Bruce、Conference_man、Conference_woman、Dan、Edward、Lucy、Molly、Old_man_Josh、Old_woman_Jenny、Pier、Rob、Roki、Samuel |
| `_Spritesheet_Layout_Guide.png` | 1 | 原作者提供的角色表布局说明（哪一行是什么动作） |

顾客类型覆盖较全：普通男女、老人、保安、办公男女等，够做不同客群；想要更多长相可用角色生成器自己拼。

### 5_Shopkeeper_Staff —— 店员 / 收银员

`Shopkeeper_Receptionist_16x16.png`、`Shopkeeper_Receptionist_2_16x16.png` 及各自的
`_Textbox_16x16.png`（带对话框版本），适合做柜台收银员 / 店员 NPC。

### 6_Ready_Made_Shop —— 现成店铺房间

`Ice_Cream_Shop_Layer_1 / 2 / 3_16x16.png`：按 1 → 2 → 3 顺序叠加就是一间完整的冰淇淋店（地板墙体 / 柜台设备 / 装饰），
`Ice_Cream_Shop_Preview_16x16.png` 是合成效果预览。可以直接当「初始店铺」模板。

---

## 三、为什么这些适合做商店

1. **主题直接对口**：杂货店、服装店、冰淇淋店三套完整图集，货架、收银、冷柜、价签、购物车、招牌都是现成的，不用自己拼。
2. **顾客与店员同画风**：同一套 Modern Interiors，顾客、店员、店内家具比例和色调一致，混用不会违和。
3. **动画齐全**：冷柜开门、烤箱烤制、收银传送带、购物车推行动画，正好对应「补货 → 上架 → 结账 → 离店」的商店循环。
4. **可扩展**：同一目录里还有单人瓦片和角色生成器，后续要做更多店铺 / 更多顾客样式都有料。

---

## 四、Unity 导入与切片建议

- **Texture Type**：Sprite (2D and UI)；本项目已是 2D 模式，导入后默认就是 Sprite。
- **Pixels Per Unit**：建议 16（一张 16×16 瓦片 = 1 世界单位）。现有原图的 meta 写的是 100，如果要和旧素材混用请统一成同一个 PPU。
- **Filter Mode**：Point (no filter)；**Compression**：None（像素风别用默认压缩）。
- **图集切片**：Sprite Mode = Multiple → Grid By Cell Size，Cell Size 16×16，Pivot 居中或底部居中。
- **动画**：帧是横排的，可整行切开后拖进 Animation 面板；总览图 / 带文字的图不要拿去切片。
- 需要一张一张摆的时候，用下面的「单人瓦片」。

---

## 五、没复制进来、但同样好用的素材（原路径，相对 `Assets/Picture`）

- **单人瓦片**（每张一个物件，适合手动摆放）：
  `moderninteriors-win/1_Interiors/16x16/Theme_Sorter_Singles/16_Grocery_Store_Singles`（489 张）、
  `21_Clothing_Store_Singles`（494 张）、`24_Ice_Cream_Shop_Singles`（102 张）。
  注意：文件名只有编号，没有描述。
- **角色生成器**（组合出上千种顾客）：
  `moderninteriors-win/2_Characters/Character_Generator/`，叠放顺序 BODY → EYES → OUTFIT → HAIRSTYLE → ACCESSORY，
  说明见同目录 `CHARACTER_GENERATOR.txt`。
- **其他分辨率**：`moderninteriors-win/1_Interiors/32x32`、`48x48`（内容相同，像素放大）。
- **其他店铺主题**：Museum、Gym、Shooting Range、Japanese Interiors、Hospital 等（`.../16x16/Theme_Sorter/`）。
- **免费版完整图集**：`Modern_Interiors_Free_v2.2/Modern tiles_Free/Interiors_free/16x16/Interiors_free_16x16.png`。
- **调色板**：`moderninteriors-win/Palettes/palette_interiors.png`（改色 / 扩图时保持配色一致）。

---

## 六、来源与许可

- 素材来自 **Modern Interiors**（作者 LimeZu），商用 / 分发请遵守原包 `LICENSE`。
- 本文件夹只是把原图**复制归类**，未修改任何像素；原文件仍在上面的原路径中。
