using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ShopManager : MonoBehaviour
{
    public int coins;
    public TextMeshProUGUI coinsText;
    public PlayerStats playerStats;
    public PetStats laserPetStats;
    public PetStats cryoPetStats;
    public PetStats energyWavePetStats;

    [Header("Buttons")]
    public Button healthButton;
    public Button healthRegenButton;
    public Button damageButton;
    public Button critDamageButton;
    public Button critRateButton;
    public Button attackSpeedButton;

    public Button laserPetButton;
    public Button cryoPetButton;
    public Button energyWavePetButton;

    [Header("TextMeshPro")]
    public TextMeshProUGUI healthPriceText;
    public TextMeshProUGUI healthRegenPriceText;
    public TextMeshProUGUI damagePriceText;
    public TextMeshProUGUI critDamagePriceText;
    public TextMeshProUGUI critRatePriceText;
    public TextMeshProUGUI attackSpeedPriceText;

    public TextMeshProUGUI laserPetPriceText;
    public TextMeshProUGUI cryoPetPriceText;
    public TextMeshProUGUI energyWavePetPriceText;

    [Header("Price")]
    public int healthPrice;
    public int healthRegenPrice;
    public int damagePrice;
    public int critDamagePrice;
    public int critRatePrice;
    public int attackSpeedPrice;

    public int laserPetPrice;
    public int cryoPetPrice;
    public int energyWavePetPrice;

    [Header("Price Scaling")]
    public float healthPriceScale;
    public float healthRegenPriceScale;
    public float damagePriceScale;
    public float critDamagePriceScale;
    public float critRatePriceScale;
    public float attackSpeedPriceScale;

    public float laserPetPriceScale;
    public float cryoPetPriceScale;
    public float energyWavePetPriceScale;

    [Header("Level")]
    public int healthLevel;
    public int healthRegenLevel;
    public int damageLevel;
    public int critDamageLevel;
    public int critRateLevel;
    public int attackSpeedLevel;

    public int laserPetLevel;
    public int cryoPetLevel;
    public int energyWavePetLevel;

    [Header("Coin Variables")]
    [HideInInspector] public float lerpCoins;
    public float lerpDuration;
    private float lerpTime = 0f;

    private void Start()
    {
        LoadData();

        playerStats = FindAnyObjectByType<PlayerStats>();
        SetButtonFunctions();
        UpdatePrices(); // Calculate initial prices
        UpdateButtonState();
        playerStats.UpdateStats();

        laserPetStats.gameObject.SetActive(laserPetLevel >= 1);
        cryoPetStats.gameObject.SetActive(cryoPetLevel >= 1);
        energyWavePetStats.gameObject.SetActive(energyWavePetLevel >= 1);  

        laserPetStats.UpdateStats();
        cryoPetStats.UpdateStats();
        energyWavePetStats.UpdateStats();

    }

    private void Update()
    {
        CoinLerp();
    }


    // Calculate all current upgrade prices
    private void UpdatePrices()
    {
        healthPrice = CalculatePrice(10, healthLevel - 1, healthPriceScale);
        healthRegenPrice = CalculatePrice(10, healthRegenLevel - 1, healthRegenPriceScale);
        damagePrice = CalculatePrice(10, damageLevel - 1, damagePriceScale);
        critDamagePrice = CalculatePrice(10, critDamageLevel - 1, critDamagePriceScale);
        critRatePrice = CalculatePrice(30, critRateLevel - 1, critRatePriceScale);
        attackSpeedPrice = CalculatePrice(30, attackSpeedLevel - 1, attackSpeedPriceScale);

        laserPetPrice = CalculatePrice(40, laserPetLevel, laserPetPriceScale);
        cryoPetPrice = CalculatePrice(30, cryoPetLevel, cryoPetPriceScale);
        energyWavePetPrice = CalculatePrice(50, energyWavePetLevel, energyWavePetPriceScale);
    }

    public void UpdateButtonState()
    {
        UpdatePrices(); // Always update prices first
        coinsText.text = $": {coins}";
        PlayerPrefs.SetInt("Credits", coins);

        // Enable/Disable buttons
        healthButton.interactable = coins >= healthPrice;
        healthRegenButton.interactable = coins >= healthRegenPrice;
        damageButton.interactable = coins >= damagePrice;
        critDamageButton.interactable = coins >= critDamagePrice;

        critRateButton.interactable = coins >= critRatePrice && critRateLevel < 20;
        attackSpeedButton.interactable = coins >= attackSpeedPrice && attackSpeedLevel < 20;

        laserPetButton.interactable = coins >= laserPetPrice;
        cryoPetButton.interactable = coins >= cryoPetPrice;
        energyWavePetButton.interactable = coins >= energyWavePetPrice;

        // Price texts
        healthPriceText.text = healthPrice.ToString();
        healthRegenPriceText.text = healthRegenPrice.ToString();
        damagePriceText.text = damagePrice.ToString();
        critDamagePriceText.text = critDamagePrice.ToString();

        critRatePriceText.text = (critRateLevel < 20) ? critRatePrice.ToString() : "Max";
        attackSpeedPriceText.text = (attackSpeedLevel < 20) ? attackSpeedPrice.ToString() : "Max";

        laserPetPriceText.text = laserPetPrice.ToString();
        cryoPetPriceText.text = cryoPetPrice.ToString();
        energyWavePetPriceText.text = energyWavePetPrice.ToString();
    }

    public void SetButtonFunctions()
    {
        healthButton.onClick.AddListener(HealthUpgrade);
        healthRegenButton.onClick.AddListener(HealthRegenUpgrade);
        damageButton.onClick.AddListener(DamageUpgrade);
        critDamageButton.onClick.AddListener(CritDamageUpgrade);
        critRateButton.onClick.AddListener(CritRateUpgrade);
        attackSpeedButton.onClick.AddListener(AttackSpeedUpgrade);

        laserPetButton.onClick.AddListener(LaserPetUpgrade);
        cryoPetButton.onClick.AddListener(CryoPetUpgrade);
        energyWavePetButton.onClick.AddListener(EnergyWavePetUpgrade);
    }

    #region Upgrade Price Calculation
    // Shared price calculation
    private int CalculatePrice(int basePrice, int level, float increasePercent)
    {
        float price = basePrice;
        for (int i = 0; i < level; i++)
        {
            price += price * increasePercent;
        }
        //price = (int)(Math.Round(price / 5.0) * 5);
        return (int)price;
    }

    public void HealthUpgrade()
    {
        if (coins >= healthPrice)
        {
            coins -= healthPrice;
            healthLevel++;
            PlayerPrefs.SetInt("Health Level", healthLevel);
            UpdateButtonState();
            playerStats.UpdateStats();
        }
    }

    public void HealthRegenUpgrade()
    {
        if (coins >= healthRegenPrice)
        {
            coins -= healthRegenPrice;
            healthRegenLevel++;
            PlayerPrefs.SetInt("Health Regen Level", healthRegenLevel);
            UpdateButtonState();
            playerStats.UpdateStats();
        }
    }

    public void DamageUpgrade()
    {
        if (coins >= damagePrice)
        {
            coins -= damagePrice;
            damageLevel++;
            PlayerPrefs.SetInt("Damage Level", damageLevel);
            UpdateButtonState();
            playerStats.UpdateStats();
        }
    }

    public void CritDamageUpgrade()
    {
        if (coins >= critDamagePrice)
        {
            coins -= critDamagePrice;
            critDamageLevel++;
            PlayerPrefs.SetInt("Crit Damage Level", critDamageLevel);
            UpdateButtonState();
            playerStats.UpdateStats();
        }
    }

    public void CritRateUpgrade()
    {
        if (coins >= critRatePrice)
        {
            coins -= critRatePrice;
            critRateLevel++;
            PlayerPrefs.SetInt("Crit Rate Level", critRateLevel);
            UpdateButtonState();
            playerStats.UpdateStats();
        }
    }

    public void AttackSpeedUpgrade()
    {
        if (coins >= attackSpeedPrice)
        {
            coins -= attackSpeedPrice;
            attackSpeedLevel++;
            PlayerPrefs.SetInt("Attack Speed Level", attackSpeedLevel);
            UpdateButtonState();
            playerStats.UpdateStats();
        }
    }

    public void LaserPetUpgrade()
    {
        if (coins >= laserPetPrice)
        {
            coins -= laserPetPrice;
            laserPetLevel++;
            PlayerPrefs.SetInt("Laser Pet Level", laserPetLevel);
            UpdateButtonState();
            if (laserPetLevel > 1)
            {
                laserPetStats.UpdateStats();
            }
            else
            {
                laserPetStats.gameObject.SetActive(true);
            }
        }
    }

    public void CryoPetUpgrade()
    {
        if (coins >= cryoPetPrice)
        {
            coins -= cryoPetPrice;
            cryoPetLevel++;
            PlayerPrefs.SetInt("Cryo Pet Level", cryoPetLevel);
            UpdateButtonState();
            if (cryoPetLevel > 1)
            {
                cryoPetStats.UpdateStats();
            }
            else
            {
                cryoPetStats.gameObject.SetActive(true);
            }
        }
    }

    public void EnergyWavePetUpgrade()
    {
        if (coins >= energyWavePetPrice)
        {
            coins -= energyWavePetPrice;
            energyWavePetLevel++;
            PlayerPrefs.SetInt("Energy Wave Pet Level", energyWavePetLevel);
            UpdateButtonState();
            if (energyWavePetLevel > 1)
            {
                energyWavePetStats.UpdateStats();
            }
            else
            {
                energyWavePetStats.gameObject.SetActive(true);
            }
        }
    }

    #endregion

    public int PetLevel(PetType type)
    {
        if (type == PetType.Laser)
        {
            return laserPetLevel;
        }
        else if (type == PetType.Cryo)
        {
            return cryoPetLevel;
        }
        else
        {
            return energyWavePetLevel;
        }
    }

    public void LoadData()
    {
        coins = PlayerPrefs.GetInt("Credits", coins);

        healthLevel = PlayerPrefs.GetInt("Health Level");
        healthRegenLevel = PlayerPrefs.GetInt("Health Regen Level");
        damageLevel = PlayerPrefs.GetInt("Damage Level");
        critDamageLevel = PlayerPrefs.GetInt("Crit Damage Level");
        critRateLevel = PlayerPrefs.GetInt("Crit Rate Level");
        attackSpeedLevel = PlayerPrefs.GetInt("Attack Speed Level");

        laserPetLevel = PlayerPrefs.GetInt("Laser Pet Level");
        cryoPetLevel = PlayerPrefs.GetInt("Cryo Pet Level");
        energyWavePetLevel = PlayerPrefs.GetInt("Energy Wave Pet Level");

    }

    #region Coin Text Functions
    public void AddCoins(int addCoins)
    {
        coins += addCoins;
        lerpTime = 0;
        StartCoroutine(AddCoinColorChange());
        StartCoroutine(SizeLerp());
    }

    void CoinLerp()
    {
        if (lerpTime < lerpDuration)
        {
            lerpTime += Time.deltaTime; // Increase lerp timer
            lerpCoins = Mathf.Lerp(lerpCoins, coins, lerpTime / lerpDuration); // Lerp from 0 to targetScore
            coinsText.text = lerpCoins.ToString("0");
        }
        else
        {
            coinsText.text = coins.ToString("0");
        }
    }

    IEnumerator AddCoinColorChange()
    {
        Color colorA = Color.white;
        Color colorB = Color.green;
        Color colorC = Color.yellow;
        float colorT = 0;

        while (colorT < 1)
        {
            colorT += Time.deltaTime / 0.2f;
            coinsText.color = Color.Lerp(colorC, colorB, colorT);
            yield return null;
        }

        colorT = 0;

        while (colorT < 1)
        {
            colorT += Time.deltaTime / 1f;
            coinsText.color = Color.Lerp(colorB, colorA, colorT);
            yield return null;
        }
    }

    IEnumerator SizeLerp()
    {
        float val = 1f;
        float sizeA = 1f;
        float sizeB = 1.25f;
        float t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / 0.1f;
            val = Mathf.Lerp(sizeA, sizeB, t);
            coinsText.transform.localScale = new Vector3(val, val, val);
            yield return null;
        }

        t = 0;

        while (t < 1)
        {
            t += Time.deltaTime / 1f;
            val = Mathf.Lerp(sizeB, sizeA, t);
            coinsText.transform.localScale = new Vector3(val, val, val);
            yield return null;
        }
    }
    #endregion
}