using UnityEngine;

namespace MeyaBattleRoyale
{
    public class WeaponController : MonoBehaviour
    {
        [Header("Weapon")]
        [SerializeField] private Camera aimCamera;
        [SerializeField] private float damage = 20f;
        [SerializeField] private float range = 120f;
        [SerializeField] private float shotsPerSecond = 6f;
        [SerializeField] private int magazineSize = 30;
        [SerializeField] private float reloadSeconds = 1.8f;
        [SerializeField] private LayerMask hitMask = ~0;

        private int ammo;
        private float nextShotTime;
        private bool reloading;

        public int AmmoInMagazine => ammo;
        public bool IsReloading => reloading;

        private void Start()
        {
            ammo = magazineSize;
            if (aimCamera == null) aimCamera = Camera.main;
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.R) || MobileInput.ConsumeReload())
                StartCoroutine(Reload());

            if (Input.GetButton("Fire1") || MobileInput.FireHeld)
                TryFire();
        }

        private void TryFire()
        {
            if (reloading || ammo <= 0 || Time.time < nextShotTime || aimCamera == null) return;
            nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
            ammo--;

            Ray ray = new Ray(aimCamera.transform.position, aimCamera.transform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, range, hitMask))
            {
                PlayerHealth health = hit.collider.GetComponentInParent<PlayerHealth>();
                if (health != null && health.gameObject != gameObject)
                    health.TakeDamage(damage);
            }
        }

        private System.Collections.IEnumerator Reload()
        {
            if (reloading || ammo == magazineSize) yield break;
            reloading = true;
            yield return new WaitForSeconds(reloadSeconds);
            ammo = magazineSize;
            reloading = false;
        }
    }
}
