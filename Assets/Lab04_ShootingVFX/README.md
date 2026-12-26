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
