# Kịch bản Playable – Keyboard Escape (tsunami-2)

Ngày: 2026-12-10 · Nguồn: `D:\Clone Resources\tsunami-2\Assets\MiniGames\KeyboardEscape`
Trạng thái: **Đã duyệt kịch bản (2026-12-10), chưa triển khai.**

## 1. Mục tiêu
- Làm playable Luna dựa trên mode **Keyboard Escape** của game tsunami-2.
- UX/UI giống y game. Tutorial làm lại 1:1 theo đúng những gì có trong game (không thêm bàn tay, chữ hay âm thanh nằm ngoài game).
- Chỉ dùng **Lobby + Stage 1, 2, 3**.
- Dung lượng build **< 5MB**. UI tối ưu cho cả màn hình ngang và dọc.

**Không làm:** Shop, Quest, LuckySpin, Daily Login, Rebirth, Online Gift, Teleport (các nút này chỉ hiển thị cho giống game, bấm vào thì tính là click hoặc mở store theo field). Không làm NPC, quảng cáo trong game, sự kiện X2 EXP, tsunami (sóng chỉ có từ Stage 6).

**Coi là thất bại nếu:** nhìn khác game (sai font, sai màu, sai bố cục HUD), vượt 5MB, hoặc tutorial bị thêm thắt so với game.

## 2. Cách làm (đã chọn B)
| | Cách | Đánh đổi |
|---|---|---|
| A | Port nguyên script source (ECM2, Cinemachine, HAVIGAME, UniTask, Odin) | Logic giống tuyệt đối nhưng nặng, Luna hỗ trợ kém, khó đạt < 5MB |
| **B ✔** | Dựng lại logic trên khung `_Playable_` của PA_Craft (PlayerController, joystick, CameraController, GameManager, AudioManager), copy UI và prefab map từ source, viết lại shader sang Built-in | Gọn, an toàn trên Luna. Phải tự viết lại công thức (đã có đủ số liệu bên dưới) |

## 3. Kịch bản người chơi (timeline)
1. **Mở game**
   - Nhân vật đứng ở Lobby, camera third-person phía sau lưng (khoảng cách 9, FOV 45, góc ban đầu lấy theo scene source).
   - Nhạc nền `KE_Music` bắt đầu phát.
   - HUD hiện đầy đủ: thanh EXP (Level 1, 0/100), khung Speed, khung Trophy (0), lưới nút góc trái, nút Settings, joystick và nút Jump.
2. **Tutorial (bắt đầu ngay)**
   - Vệt mũi tên xanh phát sáng nằm sát mặt đất, nối từ nhân vật tới **ReturnZone 1**.
   - Mũi tên chạy dần về phía đích. Vệt cập nhật mỗi frame theo vị trí nhân vật.
3. **Di chuyển**
   - Kéo joystick để chạy, kéo màn hình để xoay camera.
   - Mỗi 1m chạy trên mặt đất tính là 1 bước. Mỗi bước được cộng exp, chữ "+N" bay lên trên đầu nhân vật, và phím bàn phím dưới chân lún xuống kèm tiếng click (`Creamy_1..11`).
4. **Lên level:** exp đủ thì Level tăng, tốc độ tăng, phát `UpgradeSound` và hiệu ứng LevelUp.
5. **Chạm ReturnZone 1**
   - Nhận +1 cúp: khung Trophy đếm lên, hiệu ứng nổ hạt, phát `TrophyEarned`.
   - Nhân vật được đưa về Lobby. Vệt mũi tên tắt, tutorial hoàn thành.
6. **Chơi tự do:** đi vào Stage 1 → 2 → 3, đi qua checkpoint, né hố, né quái Gugugaga (Stage 2) và bóng lăn (Stage 3). Có thể đứng lên máy chạy để cày exp.
7. **Chết:** phát `KE_hurt-4`, nhân vật vỡ ra (ragdoll), sau 1s hồi sinh ở checkpoint gần nhất. Không có panel Revive vì nó gắn với quảng cáo.
8. **Kết thúc:** khi đạt điều kiện của End Mode, gọi `GameManager.EndGame()`, mở store và hiện nút CTA phủ toàn màn hình.

## 4. Luật chơi (giữ nguyên số liệu source)
- **Exp mỗi bước theo số cúp:**

  | Cúp | 0 | 3 | 10 | 30 |
  |---|---|---|---|---|
  | Exp/bước | 1 | 3 | 11 | 30 |

- **Exp cần để lên level:** `100 × 1.118^(level−1)`.
- **Tốc độ:** `5 + 0.375 × (level−1)`.
- **Nhảy:** lực 14.2, gravity scale 2.5 (quy đổi sang Rigidbody của PlayerController).
- **ReturnZone 1 / 2 / 3** cho **1 / 3 / 10** cúp, sau đó đưa nhân vật về Lobby.
- **Máy chạy**
  - Hệ số exp: Base ×1, Golden ×3, Angelic ×50 (lấy theo đúng các máy đang đặt ở Lobby, Stage 2 và Stage 3 trong scene).
  - Khi đi vào máy, panel "x{N} Exp/Step" hiện ra kèm nút Use.
  - Bấm Use thì nhân vật đứng vào slot và chạy tại chỗ. Exp tăng theo `tốc độ × hệ số` mỗi giây, nhạc đổi sang `DFOBack`.
  - Kéo joystick để rời máy.
- **Checkpoint:** chạm checkpoint id N thì ghi nhận "đã tới Stage N" (bảng tên "Stage N" giống game).
- **Bẫy**
  - Stage 1 và 3 có DeathZone (rơi xuống là chết).
  - Stage 2 có Gugugaga: tốc độ 5, đuổi theo người chơi trong vùng 48×50, bước chân phát `MonsterStep` mỗi 0.5s.
  - Stage 3 có bóng lăn: tốc độ 0.4, xuất hiện mỗi 2s.

## 5. Field Luna (một build, chọn version bằng field)
| Field | Kiểu | Ý nghĩa |
|---|---|---|
| `End Mode` | enum: Tutorial / Click / Stage / Treadmill | Điều kiện để mở store |
| `Click Count` | int | Mode Click: mỗi lần chạm màn hình hoặc bấm nút (joystick, Jump, nút HUD) là 1 click, đủ số thì mở store. Dùng `CountEvent()` có sẵn |
| `Target Stage` | int 1–3 | Mode Stage: chạm checkpoint của stage này thì mở store |
| `End Time` | int (giây) | Field có sẵn: hết giờ thì mở store (áp dụng cho mọi mode) |
| `Applovin` | bool | Field có sẵn |
| `Background Music` | AudioClip | Field có sẵn |

Cách mỗi mode kết thúc:
- **Tutorial:** mở store ngay khi chạm ReturnZone 1.
- **Treadmill:** mở store ngay khi bấm Use (lúc nhân vật đứng lên máy chạy).

## 6. UI ngang / dọc
- Copy `KeyboardEscape_GameplayPanel` (gốc 1920×1080) và các thành phần joystick/Jump trong `PlayerInputPanel`.
- Dùng `ResponsiveCanvasScaler` có sẵn: màn ngang match theo chiều rộng, màn dọc match theo chiều cao.
- Bố cục và anchor do người làm dựng tay trong Editor, script không đặt vị trí UI.
- Camera dùng `CameraFieldOfViewAdapter` để giữ khung hình khi xoay dọc.

## 7. Ngân sách dung lượng (< 5MB)
| Hạng mục | Xử lý |
|---|---|
| Nhạc `KE_Music` 2MB, `DFOBack` 2.9MB | Cắt còn đoạn loop ~20–30s, mono, bitrate thấp (~300KB mỗi file) |
| Font MuseoSansRounded 4.3MB | Tạo lại SDF chỉ gồm ký tự cần dùng, atlas 512 |
| Texture nhân vật 4096² (4.7MB) | Giảm xuống 512 |
| Texture máy chạy 4096² (13MB) | Giảm xuống 256–512 |
| Gugugaga (~4MB mesh + texture) | Giảm poly hoặc nén mesh, texture 256–512 |
| Map | Giữ Cube/Plane built-in + Keycaps (16KB). Bỏ NavMesh, occlusion và Stage 4+ |
| Shader | Viết lại `Indicator` và `Key` (Shader Graph URP) thành shader Built-in đơn giản. Đổi material Lego URP sang Standard/Unlit |

## 8. Phần để người làm tự quyết
- Gộp mesh map bằng `MeshCombinerWindow` có sẵn nếu cần giảm draw call.
- Các nút góc trái không có chức năng: chỉ đếm click (mode Click), không mở panel.
- Chi tiết ragdoll khi chết có thể đơn giản hóa nếu tốn dung lượng.
- Tham khảo bẫy Luna trong memory dự án: không dùng Dictionary khóa Object, override controller, và các API AudioSource không được hỗ trợ.
