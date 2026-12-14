using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonCrawler.UI
{
    public class GameHUD : HUDUI
    {


        [SerializeField] private ResourceBarUI healthBar;
        [SerializeField] private ResourceBarUI staminaBar;

        private void OnEnable()
        {
            GameEventsSystem.OnPlayerHealthChanged += UpdateHealth;
            GameEventsSystem.OnPlayerCharacterStarted += InitPlayerStart;
        }

        private void OnDisable()
        {
            GameEventsSystem.OnPlayerHealthChanged -= UpdateHealth;
            GameEventsSystem.OnPlayerCharacterStarted -= InitPlayerStart;
        }

        void InitPlayerStart(PlayerCharacter playerCharacter)
        {
            Health health =playerCharacter.GetComponent<Health>();
            healthBar.Initialize(health.maxHealth);
        }

        //public void Initialize(PlayerController playerController)
        //{

        //}

        private void Update()
        {

        }




        //public void SetVehicle(VehicleController vehicleController)

        //{
        //    TargetVehicleHealth = vehicleController.GetComponent<Health>();

        //    if (vehicleController.VehicleData == null) return;

        //    VehicleName.text = vehicleController.VehicleData.VehicleName;
        //    VehicleImage.sprite = vehicleController.VehicleData.Icon;

        //    WeaponsHUD weaponsHUD = GetComponentInChildren<WeaponsHUD>();
        //    if (weaponsHUD != null) 
        //    {
        //        weaponsHUD.SetWeapons(vehicleController.WeaponManager);
        //    }
        //}
        private void UpdateHealth(float health)
        {
            healthBar.SetPercent(health);
        }

        private void UpdateStamina(float stamina)
        {
            staminaBar.SetValue(stamina);
        }

    }
}