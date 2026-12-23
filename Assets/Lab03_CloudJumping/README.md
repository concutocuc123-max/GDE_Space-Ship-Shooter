## Lab 03 - Cloud Jumping

### Điều khiển
- **A / D** hoặc **← / →**: Di chuyển trái / phải
- **Space**, **W** hoặc **↑**: Nhảy (chỉ khi đứng trên mây)
- **Chuột trái** hoặc **J**: Đánh gậy tiêu diệt quái phía trước
- **Chuột phải** hoặc **E**: Bắn tia sáng dịch chuyển tới đám mây tia chạm vào (chuột phải ngắm theo con trỏ, phím **E** bắn theo hướng mặt; tốn năng lượng)
- **Esc** hoặc nút **Pause**: Tạm dừng trò chơi
### Tính năng đã hoàn thiện
- Di chuyển nhân vật 3D góc nhìn ngang bằng `Rigidbody` (`FixedUpdate` + `ForceMode.Impulse`), tự động áp dụng hướng quay ban đầu và lật góc `180°` theo hướng đi (`_facingRightYaw` / `_facingRightYaw + 180°`), camera bám mượt.
- Kiểm tra chạm đất bằng object con rỗng `GroundCheck` đặt ngay đáy `CapsuleCollider` (`Physics.CheckSphere` với `Cloud Mask`).
- Hệ thống 3 loại mây xây dựng theo **Strategy Pattern** (`ICloudEffect`): mây thường rơi sau thời gian trễ (`Cloud_Normal`), mây trơn ma sát thấp có trượt (`Cloud_Slippery`), mây đặc biệt không rơi kèm phần thưởng (`Cloud_Special`).
- Sinh mây vô tận (`CloudSpawner`) theo trọng số prefab và theo dõi cùng `KillZone`.
- Đánh gậy bằng `Physics.OverlapSphere` (`QueryTriggerInteraction.Collide`) gây sát thương qua `IDamageable`, hiệu ứng vung gậy bằng `DOTween` (quản lý và `Kill` `Sequence` an toàn).
- Tia sáng dịch chuyển bằng `Physics.RaycastAll` + `LayerMask` + `LineRenderer` (`Use World Space`), cố định mặt phẳng `Z`, bỏ qua đám mây đang đứng và tiêu hao năng lượng.
- Quái bay ngang (`FlyingMonster`) và 3 loại phần thưởng (`Health`, `Coin`, `Energy`) dùng `ICollectable`.
- Tính điểm theo quãng đường + số tiền; thua khi rơi khỏi màn hình (`KillZone` Trigger) hoặc hết máu; hiển thị `ResultPopup` và chơi lại được.
- Thanh hướng dẫn phím điều khiển đặt ở cạnh dưới màn hình (tắt `Raycast Target` để không chặn click chuột, nằm trên popup khi tạm dừng/kết thúc), tái sử dụng sprite, font, Popup và `AudioManager` từ Lab 02.

### Các file của Lab trước đã chỉnh sửa (`Assets/Lab02_.../Scripting/`)
- ##`PausePopup.cs`:
  - Thêm `using System;` cùng 3 biến callback `_onResumeOverride`, `_onReplayOverride`, `_onHomeOverride` và phương thức `SetCustomActions(Action onResume, Action onReplay, Action onHome = null)` để Lab 03 ghi đè hành động **Resume**, **Replay**, **Home** mà không phụ thuộc cứng vào `Lab01.GameManager` hay `SceneFlowManager`.
  - Bổ sung `AudioManager.Instance?.PlayButtonClick()` cho cả 3 nút bấm (`OnPressResumeBtn`, `OnPressReplayBtn`, `OnPressHomeBtn`).
  - Đặt lại `Time.timeScale = 1f` trước khi xử lý **Replay** và **Home** để tránh kẹt trạng thái dừng thời gian khi chuyển hoặc tải lại scene.
  - Khi không gọi `SetCustomActions(...)`, popup vẫn giữ nguyên luồng mặc định của Lab 02 (`GameManager.Instance.SetPaused(false)`, `SceneFlowManager.GAME_SCENE`, `SceneFlowManager.START_SCENE`).
- ##`PopupBase.cs`:
  - Thêm `transform.SetAsLastSibling()` trong `Show()` để popup luôn hiển thị ở lớp trên cùng của `Canvas` (tránh bị thanh HUD che khuất).
  - Thêm hàm `EnsureReferences()` (gọi trong `Show()` và `Hide()`) tự động gán `GetComponent<CanvasGroup>()` nếu `_BackdropGroup` chưa được kéo sẵn trên Inspector.
  - Cập nhật `_BackdropGroup.interactable` và `_BackdropGroup.blocksRaycasts` (`true` khi `Show()`, `false` khi `Hide()`) để popup không chặn thao tác chuột khi đang ẩn hoặc chạy hiệu ứng đóng.
  - Thêm kiểm tra `if (!gameObject.activeSelf)` trong `Hide(Action onHidden = null)` để thoát sớm an toàn và vẫn gọi `onHidden?.Invoke()`.
  - Gắn `.SetLink(gameObject)` vào các tween `DOFade` và `DOScale` để DOTween tự hủy tween khi object bị xóa.
- ##`ResultPopup.cs`:
  - Thêm `using System;`, 2 biến callback `_onReplayOverride`, `_onHomeOverride` và phương thức `SetCustomActions(Action onReplay, Action onHome = null)` để Lab 03 truyền hành động riêng cho **Replay** và **Home**.
  - Tách phần hiển thị thành overload `ShowResult(int finalScore, int highScore, bool isNewRecord)` để Lab 03 có thể truyền trực tiếp điểm số, kỷ lục và cờ kỷ lục mới; giữ nguyên `ShowResult(int finalScore)` gọi `SaveManager` và chuyển tiếp sang overload mới để tương thích ngược với Lab 02.
  - Gắn `.SetLink(gameObject)` cho tween `DOScale` lặp vô hạn của `_newRecordPanel`.
  - Thêm `Time.timeScale = 1f` trước khi thực hiện **Replay** và **Home**, sau đó ưu tiên gọi callback override nếu có trước khi rơi về `SceneFlowManager.GAME_SCENE` / `SceneFlowManager.START_SCENE`.
- ##`AudioManager.cs`:
  - Thêm hằng số `private const string LAB03_GAME_SCENE = "Lab03_Game";`.
  - Mở rộng điều kiện trong `PlayBgmForScene(string sceneName)` thành `sceneName == SceneFlowManager.GAME_SCENE || sceneName == LAB03_GAME_SCENE` để tự động phát nhạc nền gameplay (`PlayGameplayBgm()`) khi vào scene `Lab03_Game`.
  - Toàn bộ logic `DontDestroyOnLoad`, phát SFX (`PlaySfx`, `PlayButtonClick`), quản lý trạng thái nhạc và `PlayMenuBgm()` giữ nguyên như Lab 02.

### Mô tả ngắn các script mới (`Assets/Lab03_CloudJumping/Scripts/`)
- `IDamageable`, `ICollectable`, `ICloudEffect`: Các interface cho nhận sát thương, nhặt vật phẩm và hiệu ứng mây.
- `PlayerMover`, `PlayerStats`: Xử lý di chuyển vật lý, xoay mặt theo hướng đi, nhảy, trượt, máu, năng lượng và nhặt thưởng.
- `ClubAttacker`, `TeleportBeam`: Cơ chế vung gậy đánh quái (quản lý `DOTween.Sequence`, bắt collider trigger) và bắn tia Raycast dịch chuyển (tách điều khiển `E` / chuột phải, bỏ qua mây hiện tại).
- `CameraFollower`: Camera bám theo nhân vật mượt mà.
- `CloudPlatform`, `FallingCloudEffect`, `SlipperyCloudEffect`, `SpecialCloudEffect`: Quản lý tương tác và tác dụng của 3 loại mây.
- `CloudSpawner`: Sinh mây vô tận theo trọng số prefab trong quá trình chơi.
- `FlyingMonster`, `KillZone`: Quái bay tuần tra và vùng Trigger phát hiện rơi.
- `RewardBase`, `HealthReward`, `CoinReward`, `EnergyReward`: Các loại phần thưởng máu, tiền, năng lượng.
- `CloudGameManager`, `CloudHudPresenter`: Điều phối điểm số, trạng thái chơi và cập nhật HUD.

### Nguồn Asset & Giấy phép
- Starter assets (`Lab03_starter.unitypackage`): Tài nguyên giảng dạy môn 3D Game Engine.
- UI Sprites, Fonts, Audio: Tái sử dụng từ Lab 02.
- DOTween (HOTween v2)