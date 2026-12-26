# Cube Rush - Giải thích kỹ thuật WPF

Game chạy - nhảy né vật cản theo lối chơi của Geometry Dash, viết bằng WPF, làm gọn lại: một màn chơi, một nhân vật khối vuông, hai loại vật cản (khối và gai). Hình ảnh, màu sắc và tên game là tự thiết kế, không dùng file ảnh hay âm thanh nào.

Tài liệu này chỉ rõ **phần nào của game dùng kỹ thuật gì**, gồm cả các kỹ thuật **ngoài các bài lý thuyết** (đánh dấu **[ngoài bài]**).

---

## 1. Cách chạy thử

Mở `Geometry_Dash.slnx` bằng Visual Studio rồi nhấn **F5**. Project nhắm **.NET 8** (`net8.0-windows`), nên máy cần có .NET 8 SDK (cài kèm Visual Studio 2022 trở lên). Nếu Visual Studio của bạn không mở được file `.slnx`, hãy mở thẳng file `Geometry_Dash.csproj`.

## 2. Cách chơi

| Thao tác | Tác dụng |
|---|---|
| Space, mũi tên lên hoặc chuột trái | Nhảy. **Giữ** để nhảy liên tục mỗi khi chạm đất |
| Esc hoặc nút tròn góc trên phải | Tạm dừng / chơi tiếp |
| Space hoặc mũi tên lên khi đang tạm dừng | Chơi tiếp (cú nhấn này không làm nhân vật nhảy) |
| Enter hoặc nút tam giác | Chơi / chơi lại / chơi tiếp |
| Nút ba gạch | Về màn hình chính |

- Chạm gai là thua. Đâm vào cạnh bên hoặc đụng đầu vào đáy khối cũng thua. Đáp lên mặt trên của khối thì an toàn.
- Thua thì **không hiện bảng**: nhân vật biến thành một vòng "nổ", khoảng 0.4 giây sau game tự chơi lại từ vạch xuất phát và số "LẦN THỬ" tăng thêm 1. Nếu đi xa hơn kỷ lục thì kỷ lục được ghi lại.
- Về đích thì hiện bảng với 2 thanh phần trăm **Kỷ lục** và **Lần này** (100%). Bảng tạm dừng cũng có 2 thanh này.
- Kỷ lục được lưu vào file `kyluc.txt` cạnh file chạy nên tắt game vẫn còn.
- Màn chơi dài khoảng 39 giây, lần nào cũng giống nhau.

## 3. Các màn hình

Cả game chỉ có một cửa sổ. Các "màn hình" là những lớp xếp chồng trong cùng một `Grid`, bật tắt bằng Binding `Visibility`:

| Lớp | Hiện khi | Nội dung |
|---|---|---|
| Cảnh chơi | luôn luôn | Trời, dãy nhà, vật cản, nhân vật, mặt đất |
| Nút tạm dừng | `IsPlaying` | Nút duy nhất trên màn hình lúc đang chơi |
| Màn hình chính | `IsMenu` | Tên game, nút chơi, kỷ lục, hướng dẫn phím |
| Bảng kết quả | `IsPanelVisible` | Dùng chung cho tạm dừng và thắng: tiêu đề, 2 thanh %, nút chơi, nút ba gạch |

## 4. Cấu trúc thư mục (MVVM)

| File | Vai trò |
|---|---|
| `Models/Obstacle.cs` | **Model**: `Obstacle` và 2 lớp con `Block` (khối), `Spike` (gai) |
| `Models/LevelData.cs` | **Model**: bản đồ màn chơi viết bằng chữ (`#` khối, `^` gai, `.` trống) |
| `Models/GameEngine.cs` | **Model**: luật chơi - di chuyển, trọng lực, nhảy, va chạm. Không dính tới giao diện |
| `Models/RecordStorage.cs` | **Model**: đọc / ghi kỷ lục ra file |
| `Models/ObservableObject.cs` | Lớp cha cài `INotifyPropertyChanged` |
| `ViewModels/GameViewModel.cs` | **ViewModel**: vòng lặp trò chơi, trạng thái màn hình, các Command |
| `ViewModels/RelayCommand.cs` | Lớp cài `ICommand` |
| `MainWindow.xaml` | **View**: toàn bộ giao diện |
| `MainWindow.xaml.cs` | Code-behind: 4 hàm ngắn báo "đang giữ / đã nhả phím nhảy" (xem mục 6) |
| `Resources/Theme.xaml` | ResourceDictionary: màu, hình vẽ, Style, ControlTemplate |

Luồng mỗi khung hình: WPF gọi `OnRendering` -> `GameEngine.Update()` tính vị trí mới -> ViewModel gán `PlayerX`, `PlayerY`, `PlayerAngle`, `WorldX`... -> Binding tự dời hình trên màn hình. **Không có dòng code nào chạm trực tiếp vào control.**

---

## 5. Phần nào dùng kỹ thuật gì

### 5.1. Layout (bài 02)

| Kỹ thuật | Dùng ở đâu |
|---|---|
| **Canvas** | Cảnh chơi. Đây đúng là bài toán "cần tọa độ tuyệt đối": vật cản, nhân vật, vạch đích đặt bằng `Canvas.Left`, `Canvas.Top`, `Canvas.Bottom` |
| **Canvas.Bottom** | Vật cản và nhân vật dùng `Canvas.Bottom` = độ cao so với mặt đất, nên code tính toán không phải đổi trục Y |
| **Grid** một ô, xếp chồng | 4 lớp (cảnh chơi, nút tạm dừng, màn hình chính, bảng kết quả) nằm chung một ô nên đè lên nhau |
| **StackPanel** | Nội dung màn hình chính và bảng kết quả xếp dọc; hai nút trong bảng xếp ngang |
| **Alignment, Margin** | Nút tạm dừng neo góc trên phải bằng `HorizontalAlignment="Right"` + `VerticalAlignment="Top"` |
| **Viewbox** **[ngoài bài]** | Cảnh chơi thiết kế cố định 960 x 540; Viewbox tự phóng to / thu nhỏ theo cửa sổ mà không méo |
| **ClipToBounds** **[ngoài bài]** | Cắt bỏ phần màn chơi nằm ngoài khung 960 x 540 |

### 5.2. Controls (bài 03)

| Control | Dùng làm gì |
|---|---|
| `Button` | Nút chơi, tạm dừng, ba gạch (đều khoác ControlTemplate hình tròn) |
| `ProgressBar` | Hai thanh phần trăm Kỷ lục / Lần này (khoác ControlTemplate bo tròn có số ở giữa) |
| `ItemsControl` | Sinh ra toàn bộ vật cản từ danh sách `Obstacles` |
| `ToolTip` | Chú thích khi rê chuột lên nút |
| `TextBlock`, `Border` | Chữ, khung bảng, thân nhân vật |

### 5.3. Dependency Property và Routed Event (bài 04)

| Kỹ thuật | Dùng ở đâu |
|---|---|
| **Tunneling event** | `PreviewKeyDown`, `PreviewKeyUp`, `PreviewMouseLeftButtonUp` đặt ở `Window`: cửa sổ nhận trước mọi control con, nên luôn bắt được lúc nhả chuột dù con trỏ đang nằm trên nút |
| **Bubbling event** | `MouseLeftButtonDown` đặt ở `Grid` cảnh chơi: bấm ở đâu trong cảnh cũng nổi lên đây |
| **e.Handled** | Bấm vào `Button` thì Button tự đánh dấu sự kiện chuột là đã xử lý, nên handler nhảy ở `Grid` không chạy - bấm nút tạm dừng không làm nhân vật nhảy |
| **Thứ tự tunnel rồi mới bubble** | Nhấn Space hoặc mũi tên lên: `PreviewKeyDown` (tunnel) chạy trước và ghi nhận "đang giữ", sau đó sự kiện đi tiếp tới `KeyBinding` của phím đó. Handler không đặt `e.Handled` chính là để KeyBinding còn nhận được |
| **Attached property** | `Canvas.Left`, `Canvas.Bottom`, `Canvas.Top` |
| **Dependency Property là đích của Binding** | `Canvas.Left`, `Canvas.Bottom`, `TranslateTransform.X`, `RotateTransform.Angle`, `Visibility`, `Value`, `Text` |
| **Property Value Inheritance** | `FontFamily` đặt ở `Window`; chữ trong bảng thừa hưởng |
| **Độ ưu tiên giá trị** | Nút tạm dừng dùng Style `RoundButton` (84 x 84) nhưng đặt trực tiếp `Width="56"`: giá trị local thắng Setter |

### 5.4. Data Binding (bài 05)

| Kỹ thuật | Dùng ở đâu |
|---|---|
| **DataContext** | `<Window.DataContext><vm:GameViewModel/></Window.DataContext>` |
| **INotifyPropertyChanged** | `ObservableObject` -> `GameViewModel`. Đổi `PlayerY` là nhân vật dời theo |
| **Binding vị trí** | Nhân vật: `Canvas.Left="{Binding PlayerX}"`, `Canvas.Bottom="{Binding PlayerY}"`. Vạch đích: `Canvas.Left="{Binding FinishX}"` |
| **Binding vào Transform** | `TranslateTransform X="{Binding WorldX}"` kéo cả màn chơi; `RotateTransform Angle="{Binding PlayerAngle}"` xoay nhân vật; `BackgroundX`, `GroundX` cho nền |
| **Binding danh sách** | `ItemsSource="{Binding Obstacles}"` |
| **Mode=OneWay** | `ProgressBar.Value` (mặc định là TwoWay nên phải ghi rõ) |
| **StringFormat** | `'LẦN THỬ {0}'`, `'KỶ LỤC: {0}%'`, `'{}{0:0}%'` |
| **Converter có sẵn** | `BooleanToVisibilityConverter` bật tắt 3 lớp màn hình theo `IsMenu`, `IsPlaying`, `IsPanelVisible` |
| **RelativeSource TemplatedParent** | Số % trong thanh phần trăm lấy `Value` của chính ProgressBar đang dùng template |

### 5.5. Command và MVVM (bài 06)

| Kỹ thuật | Dùng ở đâu |
|---|---|
| **Custom ICommand** | `RelayCommand` với 4 lệnh: `PlayCommand`, `PauseCommand`, `MenuCommand`, `ResumeCommand` |
| **Một lệnh, nhiều nguồn phát** | `PlayCommand`: nút chơi ở màn hình chính, nút chơi trong bảng, phím Enter. `PauseCommand`: nút tạm dừng, phím Esc. `ResumeCommand`: phím Space, phím mũi tên lên |
| **Một lệnh, nhiều ngữ cảnh** | `PlayCommand` tự xét trạng thái: đang tạm dừng thì chơi tiếp, còn lại thì chơi lại từ đầu |
| **CanExecute** | `PauseCommand` chỉ chạy khi đang chơi hoặc đang tạm dừng; `PlayCommand` chỉ chạy khi một màn hình chờ đang hiện (màn hình chính, bảng tạm dừng, bảng thắng), nên Enter lúc đang chơi hay lúc đang "nổ" không làm lại màn; `ResumeCommand` chỉ chạy khi đang tạm dừng (nên phím nhảy lúc đang chơi vẫn chỉ là nhảy) |
| **KeyBinding** | `Window.InputBindings`: Esc, Enter, Space, mũi tên lên |
| **MVVM** | Xem mục 4. Luật chơi ở Model, trạng thái ở ViewModel, View chỉ Binding |

### 5.6. Resources, Styles, Triggers (bài 07)

| Kỹ thuật | Dùng ở đâu |
|---|---|
| **ResourceDictionary + MergedDictionaries** | `App.xaml` nạp `Resources/Theme.xaml` |
| **Resource cấp Application / Window** | Màu, hình, Style ở cấp Application; converter và DataTemplate ở `Window.Resources` |
| **StaticResource** | Mọi tham chiếu màu, hình, Style |
| **Explicit Style** | `RoundButton`, `PercentBar`, `TitleText`, `LabelText`, `HintText` |
| **BasedOn** | `BigRoundButton` kế thừa `RoundButton`, chỉ đổi kích thước |
| **Property Trigger** | Nút mờ đi một chút khi `IsPressed` |
| **EventTrigger** | `MouseEnter` / `MouseLeave` làm nút lớn lên / thu về; `Loaded` khởi động các animation chạy ngay khi mở game (xem mục 5.9) |
| **DataTrigger** | Thua (`IsDead`) thì ẩn khối vuông; tiêu đề bảng đổi sang màu xanh vàng khi thắng (`IsWon`) |
| **DataTrigger + EnterActions + Storyboard** | Khi thua: vòng "nổ"; khi bảng kết quả hiện ra: rõ dần và bật lên (xem mục 5.9) |
| **Style đặt trực tiếp trong phần tử** | `Border.Style`, `Ellipse.Style`, `TextBlock.Style` (Style dùng một lần, không cần đưa vào Resources) |

### 5.7. Templates (bài 08)

| Kỹ thuật | Dùng ở đâu |
|---|---|
| **ControlTemplate cho Button** | `RoundButton`: `Ellipse` + `ContentPresenter` -> nút hình tròn |
| **TemplateBinding** | `Ellipse.Fill` lấy `Background` của Button: nút cam và nút tạm dừng tím dùng chung một template |
| **ControlTemplate cho ProgressBar** | `PercentBar`: bo tròn, có số % ở giữa. Dùng 2 tên quy định sẵn `PART_Track`, `PART_Indicator` **[ngoài bài]** để ProgressBar tự tính độ dài phần đã tô |
| **DataTemplate theo kiểu dữ liệu** **[ngoài bài]** | 2 DataTemplate có `DataType` mà không có `x:Key`: gặp `Block` thì vẽ khối, gặp `Spike` thì vẽ gai. WPF tự chọn theo kiểu của từng phần tử, không phải viết `if` |
| **ItemsPanelTemplate** | ItemsControl vật cản dùng `Canvas` thay cho StackPanel mặc định |
| **ItemContainerStyle** **[ngoài bài]** | Đặt `Canvas.Left` / `Canvas.Bottom` cho từng vật cản bằng Binding vào `X`, `Y` của nó |

### 5.8. Geometry (bài 10)

| Kỹ thuật | Dùng ở đâu |
|---|---|
| **Cú pháp rút gọn (M, L, Z)** | Gai (`SpikeGeo`), biểu tượng chơi (`PlayIcon`) |
| **GeometryGroup + RectangleGeometry bo góc** | Biểu tượng tạm dừng (2 thanh), biểu tượng ba gạch |
| **Geometry là Resource, vẽ bằng Path** | Một `SpikeGeo` dùng cho mọi cái gai; màu do `Path.Fill` quyết định |
| **GeometryDrawing trong DrawingBrush** | Dãy nhà phía xa và mặt đất (cách vẽ thứ 2 trong bài: "vẽ trên lớp Drawing") |
| **Transform** | `TranslateTransform` (cuộn màn chơi, nền, tên game rơi xuống), `RotateTransform` (nhân vật lộn vòng), `ScaleTransform` (nút, vòng gợn sóng, vòng nổ, bảng) |

### 5.9. Animation (bài 11)

Mọi animation trong game đều viết theo phần 4 của bài: **khai báo Storyboard trong XAML**, không có dòng `BeginAnimation` nào trong code-behind.

| Hiệu ứng | Kỹ thuật | Vị trí |
|---|---|---|
| Nút lớn lên khi rê chuột, thu về khi rời chuột | **From/To/By**: `DoubleAnimation` chỉ ghi `To` (không ghi `From`) nên bắt đầu từ giá trị hiện tại. Kích hoạt bằng `EventTrigger` `MouseEnter` / `MouseLeave` trong Style | `Theme.xaml`, Style `RoundButton` |
| Vòng gợn sóng sau nút chơi ở màn hình chính | **Nhiều animation trong một Storyboard** (ScaleX, ScaleY, Opacity) + `RepeatBehavior="Forever"`. Kích hoạt bằng `EventTrigger` `Loaded` | `MainWindow.xaml`, lớp 3 |
| Tên game rơi xuống rồi nảy lúc mở game | **Key-frame**: `DoubleAnimationUsingKeyFrames` với `DiscreteDoubleKeyFrame` (nhảy ngay tới vị trí xuất phát) và `EasingDoubleKeyFrame` + `BounceEase` (nảy) | `MainWindow.xaml`, lớp 3 |
| Vạch đích nhấp nháy đổi màu | **`ColorAnimation`** trên `SolidColorBrush.Color`, `AutoReverse="True"`, `RepeatBehavior="Forever"` | `MainWindow.xaml`, màn chơi |
| Vòng "nổ" khi thua | 3 `DoubleAnimation` From/To chạy cùng lúc trong 0.35 giây: to ngang, to dọc, mờ dần. ViewModel chờ 0.4 giây (`DeathDelay`) cho animation xong rồi mới chơi lại | `MainWindow.xaml`, nhân vật |
| Bảng kết quả bật ra | `DoubleAnimation` cho `Opacity` + key-frame `EasingDoubleKeyFrame` với `BackEase` (lớn quá một chút rồi lùi về) | `MainWindow.xaml`, lớp 4 |

Các điểm của bài được dùng:

| Nội dung bài | Dùng ở đâu |
|---|---|
| **Property-based animation** | Tất cả hiệu ứng trên chỉ khai báo "thuộc tính nào, từ đâu tới đâu, trong bao lâu", WPF tự tính các giá trị ở giữa |
| **Storyboard.TargetProperty dạng đường dẫn** | `(Button.RenderTransform).(ScaleTransform.ScaleX)`, `(Rectangle.Fill).(SolidColorBrush.Color)`, `(TextBlock.RenderTransform).(TranslateTransform.Y)` - đúng cú pháp ở ví dụ 12 |
| **Animate qua Transform** | Di chuyển bằng `TranslateTransform`, phóng to bằng `ScaleTransform` (ví dụ 4 và 12) |
| **Duration, AutoReverse, RepeatBehavior** | Xem bảng trên. `FillBehavior` để mặc định (`HoldEnd`): vòng nổ kết thúc ở `Opacity = 0` nên tự biến mất |
| **4 kiểu key-frame** | Dùng 2 kiểu: Discrete và Easing (`BounceEase`, `BackEase`). Không dùng Linear và Spline |
| **EventTrigger kích hoạt Storyboard** | `Loaded`, `MouseEnter`, `MouseLeave`. Với hiệu ứng phụ thuộc dữ liệu (thua, hiện bảng) thì không có routed event nào để bắt, nên dùng `DataTrigger.EnterActions` thay cho `EventTrigger` |

**Vì sao nhân vật chạy, nhảy không dùng Storyboard?** Bài 11 gọi cách tự cập nhật theo từng nhịp là animation kiểu truyền thống (timer-based), còn kiểu của WPF là property-based. Với hiệu ứng hình ảnh thì property-based gọn hơn hẳn, nên mọi hiệu ứng ở trên đều là Storyboard. Riêng chuyển động của nhân vật thì khác: nó không biết trước điểm đến. Mỗi khung hình game phải quyết định lại: có đang đứng trên khối không, có chạm gai không, người chơi có đang giữ phím không. Storyboard cần biết trước `From`, `To`, `Duration` nên không diễn tả được việc đó; muốn ép dùng thì phải viết rất nhiều code-behind để bắt đầu / dừng từng animation. Vì vậy phần luật chơi vẫn nằm trong vòng lặp `CompositionTarget.Rendering` (mục 5.10), và nền trôi theo nhân vật cũng lấy vị trí từ đó để không bị lệch với vật cản.

### 5.10. Kỹ thuật khác ngoài các bài lý thuyết

| Kỹ thuật | Dùng ở đâu, để làm gì |
|---|---|
| **Vòng lặp trò chơi bằng `CompositionTarget.Rendering`** | `GameViewModel.OnRendering`. Sự kiện này WPF phát ra mỗi lần sắp vẽ một khung hình (khoảng 60 lần/giây), mượt hơn `DispatcherTimer` |
| **Đo thời gian bằng `Stopwatch`** | Tính số giây trôi qua giữa 2 khung hình, để tốc độ game như nhau trên máy nhanh lẫn máy chậm |
| **Bước thời gian cố định** | `GameEngine.Update` chia thời gian thành các bước 1/240 giây. Nhờ vậy va chạm không bị "xuyên qua" khi máy giật |
| **Cuộn màn hình bằng một Transform** | Vật cản đứng yên trong màn chơi; chỉ có một `TranslateTransform` kéo cả Canvas. Mỗi khung hình chỉ đổi vài con số thay vì dời 150 vật cản |
| **Nền nhiều lớp (parallax)** | Dãy nhà trôi bằng 1/4 tốc độ màn chơi nên trông ở xa |
| **DrawingBrush lát gạch (`TileMode="Tile"`)** | Một viên gạch nhỏ lặp lại vô hạn; chỉ cần dịch trong phạm vi một viên là thấy nền trôi mãi |
| **LinearGradientBrush** | Bầu trời và mặt khối chuyển màu dần |
| **Va chạm hình chữ nhật** | `GameEngine.CheckObstacles`, `HitsSpike`: hai hình chữ nhật chồng nhau khi chồng cả chiều ngang lẫn chiều dọc |
| **Vùng va chạm nhỏ hơn hình vẽ** | Gai vẽ 40 x 40 nhưng vùng nguy hiểm chỉ 14 x 24, để không thua oan khi sượt qua |
| **Bản đồ bằng chữ** | `LevelData.Sections`: sửa màn chơi chỉ là sửa mấy dòng chữ |
| **Kế thừa lớp + `is`** | `Block`, `Spike` kế thừa `Obstacle`; engine dùng `o is Spike` để phân biệt |
| **Đọc / ghi file** | `RecordStorage` (`File.ReadAllText`, `File.WriteAllText`) |

---

## 6. Code-behind còn lại những gì

`MainWindow.xaml.cs` có 4 hàm, mỗi hàm 1 - 5 dòng, cùng làm một việc: gán `Game.IsJumpHeld = true / false`.

| Hàm | Sự kiện | Việc làm |
|---|---|---|
| `Window_PreviewKeyDown` | tunnel | Space / mũi tên lên được nhấn -> đang giữ |
| `Window_PreviewKeyUp` | tunnel | Nhả phím -> hết giữ |
| `Stage_MouseLeftButtonDown` | bubble | Bấm chuột trong cảnh chơi -> đang giữ |
| `Window_PreviewMouseLeftButtonUp` | tunnel | Nhả chuột -> hết giữ |

Lý do không dùng Command ở đây: Command chỉ báo "vừa bấm", còn lối chơi này cần biết "đang giữ" để nhảy liên tục. Dùng sự kiện thì chỉ mất vài dòng; mọi thứ còn lại đều qua Binding và Command.

## 7. Các con số của trò chơi

Nằm ở đầu `Models/GameEngine.cs`:

| Hằng số | Giá trị | Ý nghĩa |
|---|---|---|
| `Cell` | 40 | Cạnh một ô, cũng là cạnh nhân vật |
| `Speed` | 400 | Tốc độ chạy: 10 ô / giây |
| `Gravity` | 4200 | Trọng lực |
| `JumpSpeed` | 840 | Vận tốc bật lên |

Từ 3 số cuối suy ra: một cú nhảy cao khoảng 2 ô (84 điểm ảnh), bay xa đúng 4 ô, mất 0.4 giây. Nếu đổi `Speed` thì nên đổi cả `Gravity` và `JumpSpeed` để cú nhảy vẫn xa 4 ô, vì màn chơi được xếp theo nhịp đó.

## 8. Sửa màn chơi

Mở `Models/LevelData.cs`, sửa mảng `Sections`. Mỗi đoạn là vài dòng chữ dài bằng nhau, dòng dưới cùng sát mặt đất:

```
"..........^.........",     <- hàng thứ 2: một cái gai nằm trên bục
"....###########....."      <- hàng sát đất: bục dài 11 ô
```

Lưu ý khi tự xếp: gai đôi (`^^`) là mức khó vừa phải; gai ba gần như không nhảy qua được; bục cách nhau 4 ô thì giữ phím là nhảy chuyền được; khối treo ở hàng thứ 3 là "mái thấp", nhảy bên dưới sẽ đụng đầu.
