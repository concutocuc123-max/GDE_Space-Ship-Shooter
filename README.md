## Lab 01: Space Ship Shooter

### Điều khiển
- **WASD / Phím mũi tên**: Di chuyển phi thuyền trong khung màn hình.
- **Chuột**: Xoay mũi phi thuyền hướng về con trỏ chuột.
- **Giữ chuột trái**: Bắn đạn liên tục theo tốc độ bắn cố định.
- **Phím R** (khi Game Over): Chơi lại từ đầu.

### Tính năng đã hoàn thành
- Phi thuyền di chuyển mượt trong giới hạn màn hình và luôn xoay mũi theo con trỏ chuột.
- Bắn đạn liên tục từ `Muzzle` theo `fireRate`; đạn tự hủy khi ra khỏi màn hình.
- Sinh ngẫu nhiên thiên thạch 2 kích cỡ (`Asteroid_S`, `Asteroid_L` khác nhau về máu, tốc độ, điểm) và tàu địch (`EnemyShip`) ở mép trên bằng `Coroutine`.
- Tàu địch định kỳ bắn đạn nhắm về phía vị trí người chơi.
- Xét va chạm hoàn toàn bằng khoảng cách `Vector3.Distance` (đạn–vật cản, vật cản–tàu, đạn địch–tàu).
- Hiệu ứng nổ từ Prefab, phát âm thanh khi bắn/nổ/trúng đòn, tính điểm và quản lý 3 mạng.
- Game Over khi hết mạng (dừng sinh vật cản, tàu phát nổ), nhấn `R` để chơi lại; hiển thị điểm & mạng trên màn hình và Console.
- **Tính năng mở rộng**: Tàu bất tử và nhấp nháy trong 2 giây sau khi trúng đòn; nhịp sinh vật cản nhanh dần theo thời gian.

### Mô tả từng Script (`Assets/Lab01_SpaceShooter/Scripting/`)
- `Core/GameState.cs`: Enum định nghĩa trạng thái `Playing` và `GameOver`.
- `Core/IDamageable.cs`: Interface chuẩn hóa hành vi nhận sát thương `TakeDamage(int)`.
- `Core/ScreenBounds.cs`: Tính ranh giới màn hình trên mặt phẳng XZ bằng `Camera.ScreenToWorldPoint`, hỗ trợ kẹp vị trí và kiểm tra ra ngoài biên.
- `Core/GameManager.cs`: Singleton quản lý điểm, mạng, kiểm tra va chạm bằng `Vector3.Distance`, xử lý Game Over, restart bằng phím `R` và hiển thị HUD/Console.
- `Player/PlayerShip.cs`: Điều khiển di chuyển (Input System), xoay theo chuột, giữ chuột trái bắn đạn, xử lý nhận sát thương và Coroutine bất tử/nhấp nháy 2 giây.
- `Combat/Bullet.cs`: Di chuyển đạn theo trục tiến và tự hủy khi vượt khỏi biên màn hình.
- `Hazards/Hazard.cs`: Lớp trừu tượng quản lý máu, di chuyển xuống dưới, hiệu ứng nổ, âm thanh và cộng điểm cho vật cản.
- `Hazards/Asteroid.cs`: Kế thừa `Hazard`, bổ sung hiệu ứng tự xoay ngẫu nhiên cho thiên thạch.
- `Hazards/EnemyShip.cs`: Kế thừa `Hazard`, dùng `InvokeRepeating` để bắn đạn về phía người chơi.
- `Hazards/HazardSpawner.cs`: Dùng `Coroutine` sinh ngẫu nhiên thiên thạch và tàu địch ở mép trên, rút ngắn chu kỳ sinh dần theo thời gian.
- `Effects/AutoDestroy.cs`: Dùng `Invoke` và `Coroutine` để thu nhỏ rồi tự hủy hiệu ứng nổ.

### Nguồn Asset & Giấy phép
- Toàn bộ model 3D, material, Prefab cơ sở và âm thanh sử dụng từ gói `Lab01_starter.unitypackage` do giảng viên môn 3D Game Engine cung cấp 
## Lab 02: Space Shooter UI

### Tính năng đã hoàn thành
- **3 màn hình hoàn chỉnh**: `Lab02_Start`, `Lab02_Loading` (dùng `LoadSceneAsync` với thanh tiến trình và icon xoay chuyển động), `Lab02_Game`.
- **Hệ thống Theme (2 bảng màu)**: Deep Space & Crimson Nebula, đổi màu tức thì và áp dụng đồng bộ cho cả 3 màn hình; lưu lựa chọn qua `PlayerPrefs`.
- **Âm thanh liên tục**: Bật/tắt nhạc nền trong `SettingPopup`, lưu trạng thái qua `PlayerPrefs`; nhạc nền dùng `DontDestroyOnLoad` nên không bị ngắt khi chuyển scene.
- **HUD theo sự kiện (Event-driven)**: Thanh máu, điểm (có hiệu ứng DOTween khi tăng) và đồng hồ thời gian chơi cập nhật theo event từ `Lab01.GameManager`; bấm nút UI không làm tàu bắn.
- **Pause & Game Over / New Record**: `PausePopup` (Resume, Replay, Home) và `ResultPopup` (điểm, điểm cao nhất, thông báo `New Record` khi phá kỷ lục, Replay, Home).
- **Hiệu ứng & Responsive**: Mọi Popup, nút bấm và điểm dùng DOTween; bố cục dùng `Scale With Screen Size` (TextMesh Pro) hiển thị chuẩn trên cả hai tỉ lệ 16:9 và 20:9.
- **Tương thích ngược**: Scene `Lab01_Game` vẫn chạy độc lập bình thường.

### Các file của Lab 01 đã sửa
- `Assets/Lab01_SpaceShooter/Scripts/Core/GameManager.cs`: Thêm cờ `_isUsingLegacyHud` (mặc định `true` cho Lab 01, tắt ở Lab 02), thêm cơ chế `Pause/Resume` (`IsPaused`, `SetPaused`, `onPauseChanged`) và tự reset `Time.timeScale = 1f`.
- `Assets/Lab01_SpaceShooter/Scripts/Player/PlayerShip.cs`: Dừng điều khiển khi game Pause và kiểm tra `EventSystem.current.IsPointerOverGameObject()` để bấm nút UI không kích hoạt bắn đạn.

### Mô tả từng Script mới (`Assets/Lab02_SpaceShooterUI/Scripts/`)
- `Data/SaveManager.cs`: Lưu và đọc High Score, Theme index, trạng thái nhạc bằng `PlayerPrefs`.
- `Data/ThemeColorRole.cs` & `Data/ThemePalette.cs`: Định nghĩa vai trò màu và bảng màu cho từng theme.
- `Managers/SceneFlowManager.cs`: Chuyển scene trực tiếp hoặc qua màn hình `Lab02_Loading`.
- `Managers/AudioManager.cs`: Singleton `DontDestroyOnLoad` phát nhạc nền xuyên suốt scene và phát SFX bấm nút.
- `Managers/ThemeManager.cs`: Singleton `DontDestroyOnLoad` quản lý bảng màu và phát `onThemeChanged`.
- `UI/Common/ThemeElement.cs`: Tự động cập nhật màu của `Image`/`TMP_Text` theo `ThemeManager`.
- `UI/Common/ButtonFeedback.cs`: Hiệu ứng nhún khi nhấn/thả nút bằng DOTween và phát tiếng bấm.
- `UI/Common/PopupBase.cs`: Lớp cha hiệu ứng mở/đóng popup bằng DOTween (`SetUpdate(true)`).
- `UI/Popups/SettingPopup.cs`: Cửa sổ chọn theme và bật/tắt nhạc nền.
- `UI/Popups/PausePopup.cs`: Cửa sổ tạm dừng với các nút Resume, Replay, Home.
- `UI/Popups/ResultPopup.cs`: Cửa sổ Game Over hiển thị điểm, kỷ lục và hiệu ứng New Record.
- `UI/Screens/StartScreen.cs`: Màn hình chính hiển thị tên game, kỷ lục, nút Play và Settings.
- `UI/Screens/LoadingScreen.cs`: Màn hình tải game bất đồng bộ với thanh tiến trình và icon xoay.
- `UI/Screens/GameHudScreen.cs`: HUD nghe event điểm/mạng/Game Over từ `Lab01.GameManager`.

### Nguồn Asset & Giấy phép
- Sprite, font và âm thanh giao diện lấy từ gói `Lab02_starter.unitypackage` 
- Thư viện hiệu ứng: DOTween (HOTween v2) 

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
## Lab 04 - Shooting Game with Visual Effects

### Điều khiển
- **W / A / S / D** hoặc **phím mũi tên**: Di chuyển nhân vật
- **Di chuyển chuột**: Xoay góc nhìn (FPS)
- **Chuột trái**: Bắn đạn tiêu diệt mục tiêu
- **Space**: Nhảy
- **1 / 2 /3 ** hoặc **cuộn chuột**: Đổi vũ khí
- **Esc**: Tạm dừng / tiếp tục trò chơi 
### Tính năng đã hoàn thiện
- Di chuyển nhân vật góc nhìn thứ nhất (`FpsController`) bằng `CharacterController` kết hợp New Input System; tự khóa/mở chuột và bật/tắt điều khiển khi tạm dừng hoặc kết thúc màn.
- Hệ thống vũ khí dữ liệu hóa bằng `ScriptableObject` (`WeaponSO`), tách riêng phần hiển thị (`WeaponView`), quản lý bắn (`WeaponHolder`) và đạn (`BulletProjectile`), áp dụng **Object Pooling** (`ObjectPool<T>`) cho cả đạn và hiệu ứng va chạm/nổ (`PooledEffect`, `Stop Action = Callback`).
- Mục tiêu thùng gỗ (`TargetCrate`) có máu (`_maxHp`), phát sự kiện `onDestroyed` khi vỡ và gọi hiệu ứng mảnh gỗ 3D từ pool (`Hit_CrateDestroy`).
- Hệ thống hiệu ứng hình ảnh (**VFX** trên URP, áp dụng `Particle System`, `VFX Graph`, `Trail`, `Emission + Bloom`):
  - `Hit_Launcher`,`Hit_Rifle`,`Hit_pistol`: Hiệu ứng va chạm/nổ tia lửa, chớp sáng và khói.
  - `Hit_CrateDestroy`: Nhân bản từ `Hit_Launcher`, chuyển hệ con `Sparks` sang `Renderer → Render Mode = Mesh`, `Mesh = Cube`, `Start Size = 0.12 - 0.22`, gắn material gỗ từ starter để tạo mảnh gỗ văng ra.
  - `PortalVFX`: Particle System xoáy tròn (`Shape = Circle`, `Position = (0, 0, 0)`, `Scale = (1, 1, 1)`, `Radius = 0.75`, `Mode = Random`, `Texture = None`; `Velocity over Lifetime → Orbital Z = 2.8`, `Space = Local`; `Trails → Lifetime = 0.3`, `Minimum Vertex Distance = 0.06`, `Width over Trail` dốc `1 → 0`, `Color over Trail` giảm Alpha về `0`; tắt `Play On Awake`), gán `Particle_Glow` cho cả `Material` và `Trail Material` trong `Renderer` (khắc phục cảnh báo thiếu `Trail Material` và lỗi texture hồng).
  - Hiệu ứng môi trường (Environment VFX) trang trí trong scene.
- Cổng dịch chuyển (`PortalGate`) hỗ trợ `ParticleSystem` và/hoặc `VisualEffect` (`"OnPlay"` / `"OnStop"`): khởi đầu ở trạng thái đóng (`ClosedBlocker` bật có collider cứng chặn lối, trigger collider tắt, hiệu ứng dừng sạch); mở khi phá hết toàn bộ mục tiêu kèm âm thanh `_openClip` và chỉ kích hoạt khi `"Player"` đi vào.
- Quản lý đa màn chơi `Lab04_Level1` → `Lab04_Level2` (`_isLastLevel = true`) qua `LevelManager`: cập nhật số mục tiêu (`onTargetsChanged`), trạng thái cổng (`onPortalOpened`), chuyển màn hoặc gọi `FinishGame()`.
- Tái sử dụng UI Popup (`PausePopup`, `ResultPopup`), `SaveManager`, `SceneFlowManager` và `AudioManager` từ Lab 02 / Lab 03 (`PausePopup` chơi lại màn hiện tại, `ResultPopup` quay về `Lab04_Level1` và nút `Home` về `START_SCENE`); nhạc nền tự động chuyển riêng giữa màn 1 và màn 2.

### Các file của Lab trước đã chỉnh sửa (`Assets/Lab02_.../Scripting/`)
- **`AudioManager.cs`**:
  - Thêm 2 hằng số `private const string LAB04_LEVEL1_SCENE = "Lab04_Level1";` và `private const string LAB04_LEVEL2_SCENE = "Lab04_Level2";`.
  - Thêm 2 trường `[SerializeField]`: `_lab04Level1BgmClip` và `_lab04Level2BgmClip` trong nhóm `[Header("BGM Clips")]` (gán trên Prefab `AudioManager` hoặc **Apply All** ở `Lab04_Level1` vì bản ở `Lab04_Level2` sẽ bị hủy bởi `DontDestroyOnLoad`).
  - Tách nhánh `LAB04_LEVEL1_SCENE` và `LAB04_LEVEL2_SCENE` trong `PlayBgmForScene(string sceneName)` (fallback về `_gameplayBgmClip`, sau đó `_bgmClip`) và gọi `PlayBgm(clip, loop: true, forceRestart: false)` để tự đổi nhạc khi chuyển từ màn 1 sang màn 2, đồng thời tránh phát lặp lúc mới tải scene.
  - Giữ nguyên logic `DontDestroyOnLoad`, Lab 02 / Lab 03 (`GAME_SCENE`, `LAB03_GAME_SCENE`, `START_SCENE`), `PlaySfx`, `PlayButtonClick` và lưu trạng thái bật/tắt nhạc.
- **`ResultPopup.cs`, `PausePopup.cs`, `PopupBase.cs`**:
  - Tái sử dụng bản đã mở rộng từ Lab 03 (`SetCustomActions`, overload `ShowResult(int finalScore, int highScore, bool isNewRecord)`, trả `Time.timeScale = 1f`, `.SetUpdate(true)`, `.SetLink(gameObject)`).
  - Kiểm tra thêm trên `ResultPopup.cs`: đang dùng `private void Awake()` trong khi có `protected override void OnDestroy()`; nếu `PopupBase.cs` có `Awake()`, cần đổi sang `protected virtual void Awake()` / `protected override void Awake() { base.Awake(); ... }` để tránh bỏ qua khởi tạo lớp cha.

### Mô tả ngắn các script mới (`Assets/Lab04_ShootingVFX/Scripts/`)
- **Gameplay (`Gameplay/`)**:
  - `LevelManager.cs`: Đếm mục tiêu (`FindObjectsByType<TargetCrate>`), xử lý `Esc` tạm dừng, mở cổng khi hết mục tiêu, chuyển màn (`Lab04_Level1` → `Lab04_Level2`) và gán callback cho `PausePopup` / `ResultPopup`. 
  - `PortalGate.cs`: Điều khiển đóng/mở cổng dịch chuyển, `ClosedBlocker`, `ParticleSystem` / `VisualEffect`, âm thanh `_openClip` và sự kiện `onPlayerEntered`. *(Cập nhật tùy chọn: cho phép gán riêng `_triggerCollider`, thêm cờ `_hasPlayerEntered` chống gọi đúp và chủ động bật/tắt object con VFX.)*
  - `TargetCrate.cs`: Mục tiêu thùng gỗ có máu (`_maxHp`), phát sự kiện `onDestroyed` khi vỡ và gọi hiệu ứng `Hit_CrateDestroy` từ pool.
- **Player (`Player/`)**:
  - `FpsController.cs`: Điều khiển di chuyển và xoay góc nhìn FPS bằng `CharacterController` kết hợp New Input System; hỗ trợ bật/tắt điều khiển qua `SetControlEnabled`.
- **Pooling (`Pooling/`)**:
  - `BulletPool.cs`: Quản lý Object Pool tái sử dụng đạn.
  - `EffectPool.cs`: Quản lý Object Pool tái sử dụng các prefab hiệu ứng va chạm/phá hủy.
  - `PooledEffect.cs`: Gắn trên prefab hiệu ứng để tự trả về pool sau khi phát xong (`Stop Action = Callback`).
- **UI (`UI/`)**:
  - `ShootingHudPresenter.cs`: Cập nhật số lượng mục tiêu đã phá và trạng thái cổng (`_portalStatusTxt`) lên HUD.
- **VFX (`VFX/`)**:
  - `EnvironmentVf...`: Điều khiển hiệu ứng hình ảnh môi trường (Environment VFX) trong scene.
- **Weapons (`Weapons/`)**:
  - `BulletProjectile.cs`: Xử lý hành vi di chuyển và va chạm của viên đạn bắn ra từ pool.
  - `WeaponHolder.cs`: Quản lý vũ khí đang cầm, thao tác bắn và bật/tắt điều khiển qua `SetControlEnabled`.
  - `WeaponSO.cs`: `ScriptableObject` lưu dữ liệu cấu hình cho vũ khí.
  - `WeaponView.cs`: Điều khiển phần hiển thị hình ảnh của vũ khí.

### Nguồn Asset & Giấy phép
- Starter assets (`Lab04_starter.unitypackage`) và Tài nguyên giảng dạy môn 3D Game Engine.
- UI Sprites, Fonts, Audio: Tái sử dụng từ Lab 02.
- DOTween (HOTween v2), Unity Input System, TextMeshPro, URP và Visual Effect Graph.
Model: Kenney Space Kit (CC0). Texture hạt: Kenney Particle Pack (CC0). Âm thanh: Kenney (CC0), xem 
