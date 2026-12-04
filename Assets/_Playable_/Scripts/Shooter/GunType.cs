using System;
using UnityEngine;

namespace Playable.Shooter
{
    /// <summary>
    /// Danh sách súng đã import từ project minecraft. Luna field chọn súng cho từng ô hotbar theo enum này.
    /// </summary>
    public enum GunType
    {
        DeagleGolden,
        Deagle,
        AK47,
        M4A1,
        AWP,
        M870,
        AA12,
        MP5,
        M249,
        Minigun,
        RPG7,
        P90
    }

    [Serializable]
    public class GunData
    {
        public GunType Type;
        public string DisplayName;
        public Sprite Icon;

        [Tooltip("View model đặt sẵn dưới camera (tư thế cầm súng chỉnh tay trong scene)")]
        public GameObject ViewModel;

        [Tooltip("Đầu nòng - vị trí hiện muzzle flash")]
        public Transform Muzzle;

        public float Damage = 20f;
        public float FireInterval = 0.25f;
        public AudioClip ShotSound;
        [Range(0f, 1f)] public float ShotVolume = 0.6f;

        [Tooltip("Lùi view model khi bắn (local, đơn vị m)")]
        public float RecoilDistance = 0.04f;

        [Tooltip("Hất nòng lên khi bắn (độ)")]
        public float RecoilAngle = 6f;

        [Tooltip("Nảy view model lên khi bắn (m)")]
        public float RecoilKickUp = 0.01f;

        [Tooltip("Lắc nghiêng ngẫu nhiên khi bắn (độ)")]
        public float RecoilRoll = 2f;

        [Tooltip("Thời gian giật (nhanh)")]
        public float RecoilKickDuration = 0.05f;

        [Tooltip("Thời gian hồi về tư thế cầm (chậm, mượt). Tự giới hạn theo Fire Interval")]
        public float RecoilRecoverDuration = 0.25f;

        [Header("Reload")]
        [Tooltip("Số viên mỗi băng đạn")]
        public int MagazineSize = 12;

        [Tooltip("Thời gian lắp đạn (giây)")]
        public float ReloadDuration = 1.5f;

        [Header("Animator (anim gốc có tay)")]
        [Tooltip("Animator của view model (override controller gốc). Bỏ trống thì dùng tween trong code")]
        public Animator Animator;

        [Tooltip("0 = súng thường, 1 = súng kéo khoá sau mỗi phát (AWP, M870), 2 = Minigun")]
        public int AnimatorType;

        [Tooltip("Độ dài clip rút súng (giây) - không bắn được trong lúc rút")]
        public float DrawDuration = 0.5f;

        [Tooltip("Có clip lắp đạn riêng của khẩu này. Tắt thì dùng hoạt cảnh tween")]
        public bool HasReloadClip = true;

        [Tooltip("Khẩu không có clip reload_empty: dùng state Reload (reload_tactical / over_heat) thay thế")]
        public bool ReloadTactical;

        [Tooltip("Tốc độ lắp đạn (x lần so với anim gốc). 1.5 = nhanh hơn 50%")]
        public float ReloadSpeed = 1.5f;

        [Tooltip("Mốc trong clip lắp đạn (giây, tốc độ gốc) phát tiếng tháo băng / lắp băng / kéo khoá. " +
                 "Lấy từ event gốc của clip (AmmoInsert, SoundEnd...) - nhiều clip gốc thiếu event âm thanh")]
        public float ReloadMagOutTime = 0.1f;

        public float ReloadMagInTime = 1.2f;
        public float ReloadEndTime = 2f;

        [Tooltip("Tắt với khẩu mà clip 'lắp đạn' không phải thay băng (Minigun dùng over_heat)")]
        public bool ReloadSounds = true;

        // --- Runtime (không lưu). Không dùng Dictionary<UnityEngine.Object,...> vì trên Luna (C# -> JS)
        // key kiểu Unity Object không tra lại được ("The given key was not present in the dictionary").
        [NonSerialized] public bool HasBasePose;
        [NonSerialized] public Vector3 BaseLocalPosition;
        [NonSerialized] public Quaternion BaseLocalRotation;
        [NonSerialized] public bool AmmoInitialized;
        [NonSerialized] public int Ammo;
    }
}
