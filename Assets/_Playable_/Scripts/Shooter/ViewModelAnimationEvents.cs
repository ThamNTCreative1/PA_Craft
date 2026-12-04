using UnityEngine;

namespace Playable.Shooter
{
    /// <summary>
    /// Nhận AnimationEvent của các clip view model gốc (project minecraft) - gắn trên GameObject có Animator.
    /// Thiếu component này Unity sẽ báo lỗi "AnimationEvent ... has no receiver".
    /// Event âm thanh phát đúng khung hình tay tháo/lắp băng, kéo khoá nòng (tự nhanh theo Animator.speed).
    /// Mỗi hàm nhận AnimationEvent để chấp nhận mọi kiểu tham số (int cue...) mà clip gốc truyền vào.
    /// </summary>
    public class ViewModelAnimationEvents : MonoBehaviour
    {
        [SerializeField] private AudioSource _audioSource;
        [SerializeField] private AudioClip _boltOpenSound;
        [SerializeField] private AudioClip _boltCloseSound;
        [SerializeField] [Range(0f, 1f)] private float _volume = 0.9f;

        // --- Lắp đạn ---
        // Đa số clip gốc thiếu event âm thanh lắp đạn, nên ShooterController phát theo mốc thời gian lấy
        // từ clip (GunData.ReloadMagOut/MagIn/EndTime). Các hàm này chỉ nhận event để không báo lỗi.
        public void OnReloadSoundStart(AnimationEvent e) { }
        public void OnReloadInsertSound(AnimationEvent e) { }
        public void OnReloadSoundEnd(AnimationEvent e) { }

        // Nạp đạn do ShooterController xử lý theo thời gian lắp (ổn định cả khi bị huỷ giữa chừng).
        public void OnReloadAmmoInsert(AnimationEvent e) { }

        // Tiếng lạch cạch nhỏ trong clip gốc - bỏ qua cho playable gọn.
        public void OnReloadCue(AnimationEvent e) { }

        // --- Kéo khoá nòng (AWP, M870) ---
        public void OnBoltOpenSound(AnimationEvent e) => Play(_boltOpenSound);
        public void OnBoltCloseSound(AnimationEvent e) => Play(_boltCloseSound);

        // --- Khác ---
        // Bắn do ShooterController xử lý (đạn, tiếng súng, muzzle flash) - clip chỉ báo khung hình bắn.
        public void OnFire(AnimationEvent e) { }

        // Clip inspect không dùng trong playable.
        public void OnInspectCue(AnimationEvent e) { }

        private void Play(AudioClip clip)
        {
            if (clip != null && _audioSource != null)
            {
                _audioSource.PlayOneShot(clip, _volume);
            }
        }
    }
}
