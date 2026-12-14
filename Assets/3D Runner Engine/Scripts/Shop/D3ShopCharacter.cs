using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using System.Linq;


using UnityEngine.Purchasing;
using Unity.Services.Core;
using Unity.Services.Core.Environments;


[System.Serializable]
public class D3ShopCharacter : MonoBehaviour
{
    // Santa UI presentation bridge. Local setup never connects a store or initializes UGS.
    public SantaEndless.UI.SantaMainUI santaUI;
    int santaPreviewIndex=-1;
    public void InitializeSantaUI() { instace=this; selectPlayer=PlayerPrefs.GetInt("SelectPlayer"); selectHoverBoardr=PlayerPrefs.GetInt("selectHoverBoardr"); }
    public void ShowSantaPreview(int index)
    {
        if (PlayerCam && santaPreviewIndex==index) return;
        santaPreviewIndex=index; InstantiatePlayerCam();
    }
    public bool TryGetVerifiedPrice(D3ItemShop item,out string price)
    {
        price=null;
        if (!isIapReady || controller==null || item==null) return false;
        var product=controller.GetProducts().FirstOrDefault(p=>p.definition.id==item.ProductCode);
        if(product==null || !product.availableToPurchase || string.IsNullOrEmpty(product.metadata.localizedPriceString)) return false;
        price=product.metadata.localizedPriceString; return true;
    }
    public int selectPlayer;

    public int selectHoverBoardr;

    public static D3ShopCharacter instace;

    public D3ListItemShop TempleteListItem;
    public D3ListItemShop TempleteListItemNonConsumable;

    public Transform m_ContentHero;
    public Transform m_ContentHoverboard;
    public Transform m_ContentItems;
    public Transform m_ContentNonConsumable;

    public Scrollbar ScrollbarContentHero;
    public Scrollbar ScrollbarContentHoverboard;
    public Scrollbar ScrollbarContentItems;

    public GameObject PlayerView;
    public GameObject PlayerCam;

    public bool EnableInAppPurchasing = false;
    public bool useForGooglePlay;
    public bool useForAmazon;
    public bool useForIos;
    public bool useForMac;
    public bool useForWindows;
    public bool debug;
    public bool useReceiptValidation;

    public List<D3ItemShop> ListItemShop;


    [NonSerialized] public StoreController controller;
    public D3ItemShop Item;
    public string environment = "production";

    private bool isIapReady;



    async void Start()
    {
        if (santaUI) return;

        try
        {
            var options = new InitializationOptions()
                .SetEnvironmentName(environment);

            await UnityServices.InitializeAsync(options);
        }
        catch (Exception exception)
        {
            Debug.Log("Unity Services could not initialize in this unlinked project; shop setup will continue. " + exception.Message);
        }

        Init();
    }


    void Init()
    {
        instace = this;

        UpdateSelectCharacter();

        GenerateItems();

    }
    void InstantiatePlayerCam()
    {
        if (PlayerCam != null)
        {
            Destroy(PlayerCam);
        }

        for (int i = 0; ListItemShop.Count > i; i++)
        {
            if (ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.Character)
            {
                if (ListItemShop[i].ID == (santaPreviewIndex >= 0 ? santaPreviewIndex : selectPlayer))
                {
                    PlayerCam = Instantiate(ListItemShop[i].OnlyForCharacterTypeAddPrefab.gameObject, PlayerView.transform.position, Quaternion.identity);
                    if (santaUI) PlayerCam.tag = "Untagged";

                    if (PlayerCam.GetComponent<D3Controller>())
                    {
                        if (PlayerCam.GetComponent<D3Controller>().magnetCollider.gameObject.GetComponent<D3Magnet>() != null)
                        {
                            if (PlayerCam.GetComponent<D3Controller>().magnetCollider.GetComponent<D3Magnet>().ObjectMagnet != null)
                            {
                                PlayerCam.GetComponent<D3Controller>().magnetCollider.GetComponent<D3Magnet>().ObjectMagnet.SetActive(false);
                            }
                        }
                        if (PlayerCam.GetComponent<D3Controller>().magnetCollider != null)
                        {
                            PlayerCam.GetComponent<D3Controller>().magnetCollider.SetActive(false);
                        }
                        if (PlayerCam.GetComponent<D3Controller>().coinRotate != null)
                        {
                            PlayerCam.GetComponent<D3Controller>().coinRotate.gameObject.SetActive(false);
                        }
                        if (PlayerCam.GetComponent<D3Controller>().ImmortalityEffect != null)
                        {
                            PlayerCam.GetComponent<D3Controller>().ImmortalityEffect.SetActive(false);
                        }
                        if (PlayerCam.GetComponent<D3Controller>().ImmortalityEffect != null)
                        {
                            PlayerCam.GetComponent<D3Controller>().ImmortalityEffect.SetActive(false);
                        }
                        if (PlayerCam.GetComponent<D3Controller>().HoverBike != null)
                        {
                            PlayerCam.GetComponent<D3Controller>().HoverBike.SetActive(false);
                        }
                        if (PlayerCam.GetComponent<D3Controller>().SpecialItem != null)
                        {
                            PlayerCam.GetComponent<D3Controller>().SpecialItem.SetActive(false);
                        }
                        if (PlayerCam.GetComponent<D3Controller>().HoverBoardPositionList != null)
                        {
                            PlayerCam.GetComponent<D3Controller>().HoverBoardPositionList.SetActive(false);
                        }
                        Destroy(PlayerCam.GetComponent<D3Controller>());
                    }
                    if (instace.PlayerCam.GetComponent<D3AnimationManager>())
                    {
                        Destroy(PlayerCam.GetComponent<D3AnimationManager>());
                    }
                    if (PlayerCam.GetComponent<CharacterController>())
                    {
                        Destroy(PlayerCam.GetComponent<CharacterController>());
                    }
                    Destroy(PlayerCam.GetComponent<D3Controller>());
                    PlayerCam.name = "Player";
                    PlayerCam.transform.parent = instace.PlayerView.transform;
                    PlayerCam.GetComponent<Animator>().PlayInFixedTime("PauseUI");
                    PlayerCam.GetComponent<Animator>().SetBool("IsUIManger", true);
                }

            }
        }

        
    }


    public void UpdateSelectCharacter()
	{
        if (santaUI) { selectPlayer=PlayerPrefs.GetInt("SelectPlayer"); selectHoverBoardr=PlayerPrefs.GetInt("selectHoverBoardr"); santaUI.SelectionChanged(); return; }

		selectPlayer = PlayerPrefs.GetInt("SelectPlayer");

        selectHoverBoardr = PlayerPrefs.GetInt("selectHoverBoardr");

        InstantiatePlayerCam();
    }



    void GenerateItems()
	{
        var productDefinitions = new List<ProductDefinition>();
        var registeredProductIds = new HashSet<string>();
        bool InitShop = false;
        for (int i = 0; ListItemShop.Count > i; i++)
        {
            var item_go = Instantiate(TempleteListItem);
            var item_NonConsumable = Instantiate(TempleteListItemNonConsumable);

            if (EnableInAppPurchasing)
            {
                if (ListItemShop[i].ProductType == D3ItemShop.D3ProductType.RealMoneyConsumable)
                {
                    if (!item_go.gameObject.activeSelf)
                        item_go.gameObject.SetActive(true);
                    item_go.Item.TypeItem = ListItemShop[i].TypeItem;
                    item_go.Item.Name = ListItemShop[i].Name;
                    item_go.Item.ProductCode = ListItemShop[i].ProductCode;
                    item_go.Item.ProductType = ListItemShop[i].ProductType;
                    item_go.Item.ID = ListItemShop[i].ID;
                    item_go.Item.Cant = ListItemShop[i].Cant;
                    item_go.Item.Price = ListItemShop[i].Price;
                    item_go.Item.Image = ListItemShop[i].Image;
                    item_go.Item.Unlocked = ListItemShop[i].Unlocked;

                    if (ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.Character)
                    {
                        if (ListItemShop[i].OnlyForCharacterTypeAddPrefab != null)
                        {
                            item_go.Item.OnlyForCharacterTypeAddPrefab = ListItemShop[i].OnlyForCharacterTypeAddPrefab;

                            item_go.ContentStatistics.SetActive(true);

                            item_go.ScrollbarAddSprintTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSprintTimeMax;

                            if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SprintTime"))
                            {

                                item_go.ScrollbarAddSprintTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddSprintTime;
                                item_go.TextAddSprintTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddSprintTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSprintTimeMax;
                            }
                            else
                            {
                                item_go.ScrollbarAddSprintTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SprintTime");
                                item_go.TextAddSprintTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SprintTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSprintTimeMax;
                            }

                            item_go.ScrollbarAddSpecialTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSpecialTimeMax;

                            if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SpecialTime"))
                            {
                                item_go.ScrollbarAddSpecialTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddSpecialTime;
                                item_go.TextAddSpecialTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSpecialTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSpecialTimeMax;
                            }
                            else
                            {
                                item_go.ScrollbarAddSpecialTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SpecialTime");
                                item_go.TextAddSpecialTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SpecialTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSpecialTimeMax;
                            }

                            item_go.ScrollbarAddMultiplyTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMultiplyTimeMax;

                            if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MultiplyTime"))
                            {
                                item_go.ScrollbarAddMultiplyTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddMultiplyTime;
                                item_go.TextAddMultiplyTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMultiplyTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMultiplyTimeMax;
                            }
                            else
                            {
                                item_go.ScrollbarAddMultiplyTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MultiplyTime");
                                item_go.TextAddMultiplyTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MultiplyTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMultiplyTimeMax;
                            }

                            item_go.ScrollbarAddMagnetTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMagnetTimeMax;

                            if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MagnetTime"))
                            {
                                item_go.ScrollbarAddMagnetTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddMagnetTime;
                                item_go.TextAddMagnetTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMagnetTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMagnetTimeMax;
                            }
                            else
                            {
                                item_go.ScrollbarAddMagnetTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MagnetTime");
                                item_go.TextAddMagnetTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MagnetTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMagnetTimeMax;
                            }

                            item_go.ScrollbarAddShieldTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddShieldTimeMax;

                            if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "ShieldTime"))
                            {
                                item_go.ScrollbarAddShieldTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddShieldTime;
                                item_go.TextAddShieldTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddShieldTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddShieldTimeMax;
                            }
                            else
                            {
                                item_go.ScrollbarAddShieldTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "ShieldTime");
                                item_go.TextAddShieldTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "ShieldTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddShieldTimeMax;
                            }

                        }
                        else
                        {
                            item_go.ContentStatistics.SetActive(false);

                        }
                        item_go.gameObject.transform.SetParent(m_ContentHero);
                        item_go.transform.localScale = Vector3.one;

                    }

                    if (ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.HoverBoard)
                    {
                        item_go.ContentStatistics.SetActive(false);
                        item_go.gameObject.transform.SetParent(m_ContentHoverboard);
                        item_go.transform.localScale = Vector3.one;
                    }

                    if (ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.Life || ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.HoverboardKeyUse)
                    {
                        item_go.ContentStatistics.SetActive(false);
                        item_go.gameObject.transform.SetParent(m_ContentItems);
                        item_go.transform.localScale = Vector3.one;
                    }

                    AddProductDefinition(productDefinitions, registeredProductIds, ListItemShop[i].ProductCode, ProductType.Consumable);
                    InitShop = true;

                }

                if (ListItemShop[i].ProductType == D3ItemShop.D3ProductType.RealMoneyNoADS)
                {
                    if (!item_NonConsumable.gameObject.activeSelf)
                    {
                        item_NonConsumable.gameObject.SetActive(true);
                    }
                    item_NonConsumable.Item.TypeItem = ListItemShop[i].TypeItem;
                    item_NonConsumable.Item.Name = ListItemShop[i].Name;
                    item_NonConsumable.Item.ProductCode = ListItemShop[i].ProductCode;
                    item_NonConsumable.Item.ProductType = ListItemShop[i].ProductType;
                    item_NonConsumable.Item.ID = ListItemShop[i].ID;
                    item_NonConsumable.Item.Cant = ListItemShop[i].Cant;
                    item_NonConsumable.Item.Price = ListItemShop[i].Price;
                    item_NonConsumable.Item.Image = ListItemShop[i].Image;
                    item_NonConsumable.Item.Unlocked = ListItemShop[i].Unlocked;
                    item_NonConsumable.gameObject.transform.SetParent(m_ContentNonConsumable);
                    item_NonConsumable.transform.localScale = Vector3.one;
                    item_NonConsumable.transform.transform.localPosition = new Vector3(0f, 0f, 0f);

                    AddProductDefinition(productDefinitions, registeredProductIds, ListItemShop[i].ProductCode, ProductType.NonConsumable);
                    InitShop = true;


                }


            }

            if (ListItemShop[i].ProductType == D3ItemShop.D3ProductType.VirtualMoney)
            {
                if (!item_go.gameObject.activeSelf)
                    item_go.gameObject.SetActive(true);
                item_go.Item.TypeItem = ListItemShop[i].TypeItem;
                item_go.Item.Name = ListItemShop[i].Name;
                item_go.Item.ProductCode = ListItemShop[i].ProductCode;
                item_go.Item.ProductType = ListItemShop[i].ProductType;
                item_go.Item.ID = ListItemShop[i].ID;
                item_go.Item.Cant = ListItemShop[i].Cant;
                item_go.Item.Price = ListItemShop[i].Price;
                item_go.Item.Image = ListItemShop[i].Image;
                item_go.Item.Unlocked = ListItemShop[i].Unlocked;

                if (ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.Character)
                {
                    if (ListItemShop[i].OnlyForCharacterTypeAddPrefab != null)
                    {
                        item_go.Item.OnlyForCharacterTypeAddPrefab = ListItemShop[i].OnlyForCharacterTypeAddPrefab;

                        item_go.ContentStatistics.SetActive(true);

                        item_go.ScrollbarAddSprintTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSprintTimeMax;

                        if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SprintTime"))
                        {

                            item_go.ScrollbarAddSprintTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddSprintTime;
                            item_go.TextAddSprintTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddSprintTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSprintTimeMax;
                        }
                        else
                        {
                            item_go.ScrollbarAddSprintTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SprintTime");
                            item_go.TextAddSprintTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SprintTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSprintTimeMax;
                        }

                        item_go.ScrollbarAddSpecialTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSpecialTimeMax;

                        if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SpecialTime"))
                        {
                            item_go.ScrollbarAddSpecialTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddSpecialTime;
                            item_go.TextAddSpecialTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSpecialTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSpecialTimeMax;
                        }
                        else
                        {
                            item_go.ScrollbarAddSpecialTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SpecialTime");
                            item_go.TextAddSpecialTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "SpecialTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddSpecialTimeMax;
                        }

                        item_go.ScrollbarAddMultiplyTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMultiplyTimeMax;

                        if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MultiplyTime"))
                        {
                            item_go.ScrollbarAddMultiplyTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddMultiplyTime;
                            item_go.TextAddMultiplyTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMultiplyTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMultiplyTimeMax;
                        }
                        else
                        {
                            item_go.ScrollbarAddMultiplyTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MultiplyTime");
                            item_go.TextAddMultiplyTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MultiplyTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMultiplyTimeMax;
                        }

                        item_go.ScrollbarAddMagnetTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMagnetTimeMax;

                        if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MagnetTime"))
                        {
                            item_go.ScrollbarAddMagnetTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddMagnetTime;
                            item_go.TextAddMagnetTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMagnetTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMagnetTimeMax;
                        }
                        else
                        {
                            item_go.ScrollbarAddMagnetTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MagnetTime");
                            item_go.TextAddMagnetTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "MagnetTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddMagnetTimeMax;
                        }

                        item_go.ScrollbarAddShieldTime.maxValue = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddShieldTimeMax;

                        if (!PlayerPrefs.HasKey(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "ShieldTime"))
                        {
                            item_go.ScrollbarAddShieldTime.value = ListItemShop[i].OnlyForCharacterTypeAddPrefab.CurrentAddShieldTime;
                            item_go.TextAddShieldTime.text = ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddShieldTime + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddShieldTimeMax;
                        }
                        else
                        {
                            item_go.ScrollbarAddShieldTime.value = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "ShieldTime");
                            item_go.TextAddShieldTime.text = PlayerPrefs.GetFloat(ListItemShop[i].OnlyForCharacterTypeAddPrefab.name + "ShieldTime") + "/" + ListItemShop[i].OnlyForCharacterTypeAddPrefab.AddShieldTimeMax;
                        }

                    }
                    else
                    {
                        item_go.ContentStatistics.SetActive(false);

                    }
                    item_go.gameObject.transform.SetParent(m_ContentHero);
                    item_go.transform.localScale = Vector3.one;

                }

                if (ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.HoverBoard)
                {
                    item_go.ContentStatistics.SetActive(false);
                    item_go.gameObject.transform.SetParent(m_ContentHoverboard);
                    item_go.transform.localScale = Vector3.one;
                }

                if (ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.Life || ListItemShop[i].TypeItem == D3ItemShop.TypeItemShop.HoverboardKeyUse)
                {
                    item_go.ContentStatistics.SetActive(false);
                    item_go.gameObject.transform.SetParent(m_ContentItems);
                    item_go.transform.localScale = Vector3.one;
                }

            }

            item_go.transform.transform.localPosition = new Vector3(0f, 0f, 0f);
            item_NonConsumable.transform.transform.localPosition = new Vector3(0f, 0f, 0f);
        }
        if (EnableInAppPurchasing && InitShop)
        {
            InitializeIAP(productDefinitions);
            InitShop = false;

    }
        if (ScrollbarContentHero != null)
        {
            ScrollbarContentHero.value = 0f;
        }
        if (ScrollbarContentHoverboard != null)
        {
            ScrollbarContentHoverboard.value = 0f;
        }
        if (ScrollbarContentItems != null)
        {
            ScrollbarContentItems.value = 0f;
        }
    }


    public void OnInitiatePurchaseItem(D3ItemShop item)
    {
        Item = item;
        if (!isIapReady || controller == null || item == null)
        {
            Debug.LogWarning("Unity IAP is not ready to start a purchase.");
            return;
        }

        var product = controller.GetProducts().FirstOrDefault(storeProduct => storeProduct.definition.id == item.ProductCode);
        if (product == null || !product.availableToPurchase)
        {
            Debug.LogWarning("Unity IAP product is unavailable: " + item.ProductCode);
            return;
        }

        controller.PurchaseProduct(product);
    }

    public void CheckItemPurchase()
    {
        if (controller == null)
        {
            return;
        }

        controller.FetchPurchases();
    }

    public void RestorePurchases()
    {
#if UNITY_IOS || UNITY_STANDALONE_OSX
        if (controller != null)
        {
            controller.RestoreTransactions(OnTransactionsRestored);
        }
#else
        CheckItemPurchase();
#endif
    }

    private static void AddProductDefinition(List<ProductDefinition> definitions, HashSet<string> registeredIds, string productId, ProductType productType)
    {
        if (string.IsNullOrWhiteSpace(productId))
        {
            Debug.LogWarning("Unity IAP ignored a shop item with an empty product ID.");
            return;
        }

        if (registeredIds.Add(productId))
        {
            definitions.Add(new ProductDefinition(productId, productType));
        }
    }

    private async void InitializeIAP(List<ProductDefinition> productDefinitions)
    {
        controller = UnityIAPServices.StoreController();
        controller.OnStoreConnected += OnStoreConnected;
        controller.OnStoreDisconnected += OnStoreDisconnected;
        controller.OnProductsFetched += OnProductsFetched;
        controller.OnProductsFetchFailed += OnProductsFetchFailed;
        controller.OnPurchasesFetched += OnPurchasesFetched;
        controller.OnPurchasesFetchFailed += OnPurchasesFetchFailed;
        controller.OnPurchasePending += OnPurchasePending;
        controller.OnPurchaseFailed += OnPurchaseFailed;
        controller.OnPurchaseDeferred += OnPurchaseDeferred;
        controller.OnPurchaseConfirmed += OnPurchaseConfirmed;
        controller.ProcessPendingOrdersOnPurchasesFetched(true);

        try
        {
            await controller.Connect();
            controller.FetchProducts(productDefinitions);
        }
        catch (Exception exception)
        {
            Debug.LogError("Unity IAP store connection failed: " + exception.Message);
        }
    }

    private void OnStoreConnected()
    {
        // Connection completion is awaited in InitializeIAP; this callback is required by the IAP v5 store service.
    }

    private void OnProductsFetched(List<Product> products)
    {
        isIapReady = true;
        controller.FetchPurchases();
    }

    private void OnProductsFetchFailed(ProductFetchFailed failure)
    {
        isIapReady = false;
        Debug.LogError("Unity IAP product fetch failed: " + failure.FailureReason);
    }

    private void OnPurchasesFetched(Orders orders)
    {
        foreach (var order in orders.ConfirmedOrders)
        {
            RestoreNonConsumableEntitlements(order);
        }

        PlayerPrefs.Save();
    }

    private void OnPurchasesFetchFailed(PurchasesFetchFailureDescription failure)
    {
        Debug.LogWarning("Unity IAP purchase restoration failed: " + failure.Message);
    }

    private void OnPurchasePending(PendingOrder order)
    {
        bool fulfilled = true;
        foreach (var cartItem in order.CartOrdered.Items())
        {
            var shopItem = FindShopItem(cartItem.Product.definition.id);
            if (shopItem == null || !GrantPurchase(shopItem))
            {
                fulfilled = false;
            }
        }

        if (!fulfilled)
        {
            Debug.LogError("Unity IAP left an order pending because its product could not be fulfilled.");
            return;
        }

        PlayerPrefs.Save();
        controller.ConfirmPurchase(order);
    }

    private bool GrantPurchase(D3ItemShop purchasedItem)
    {
        Item = purchasedItem;

        if (purchasedItem.ProductType == D3ItemShop.D3ProductType.RealMoneyNoADS)
        {
            GrantNoAdsEntitlement(purchasedItem);
            Debug.Log("Purchase: " + purchasedItem.ProductCode);
            return true;
        }

        if (purchasedItem.ProductType != D3ItemShop.D3ProductType.RealMoneyConsumable)
        {
            return false;
        }

        if (purchasedItem.TypeItem == D3ItemShop.TypeItemShop.Life)
        {
            D3GameData.SaveLife(PlayerPrefs.GetInt("Life") + purchasedItem.Cant);
            UpdateShopText();
        }

        if (purchasedItem.TypeItem == D3ItemShop.TypeItemShop.HoverboardKeyUse)
        {
            D3GameData.SaveHoveBoard(PlayerPrefs.GetInt("HoveBoard") + purchasedItem.Cant);
            UpdateShopText();
        }

        if (purchasedItem.TypeItem == D3ItemShop.TypeItemShop.Character)
        {
            purchasedItem.Unlocked = 1;
            PlayerPrefs.SetInt(purchasedItem.Name + purchasedItem.ID, 1);
            UpdateShopText();
            if (selectPlayer != purchasedItem.ID)
            {
                PlayerPrefs.SetInt("SelectPlayer", purchasedItem.ID);
                UpdateSelectCharacter();
            }
        }

        if (purchasedItem.TypeItem == D3ItemShop.TypeItemShop.HoverBoard)
        {
            purchasedItem.Unlocked = 1;
            PlayerPrefs.SetInt(purchasedItem.Name + purchasedItem.ID, 1);
            UpdateShopText();
            if (selectHoverBoardr != purchasedItem.ID)
            {
                PlayerPrefs.SetInt("selectHoverBoardr", purchasedItem.ID);
                UpdateSelectCharacter();
            }
        }

        return true;
    }

    private void RestoreNonConsumableEntitlements(Order order)
    {
        foreach (var cartItem in order.CartOrdered.Items())
        {
            var shopItem = FindShopItem(cartItem.Product.definition.id);
            if (shopItem != null && shopItem.ProductType == D3ItemShop.D3ProductType.RealMoneyNoADS)
            {
                GrantNoAdsEntitlement(shopItem);
            }
        }
    }

    private void GrantNoAdsEntitlement(D3ItemShop purchasedItem)
    {
        purchasedItem.Unlocked = 1;
        PlayerPrefs.SetInt("EnableUnityADS", 1);
        if (D3ADSManager.D3AdsManager != null && D3ADSManager.D3AdsManager.EnableUnityADS)
        {
            D3ADSManager.D3AdsManager.DisableADS();
        }
    }

    private D3ItemShop FindShopItem(string productId)
    {
        return ListItemShop.FirstOrDefault(shopItem => shopItem.ProductCode == productId);
    }

    private void UpdateShopText()
    {
        if (D3TitleCharacter.instance != null)
        {
            D3TitleCharacter.instance.UpdateText();
        }
    }

    private void OnTransactionsRestored(bool success, string error)
    {
        if (success)
        {
            Debug.Log("Unity IAP transactions restored.");
        }
        else
        {
            Debug.LogWarning("Unity IAP transaction restoration failed: " + error);
        }
    }

    private void OnStoreDisconnected(StoreConnectionFailureDescription failure)
    {
        isIapReady = false;
        Debug.LogWarning("Unity IAP store disconnected: " + failure.Message);
    }

    private void OnPurchaseFailed(FailedOrder order)
    {
        Debug.LogWarning("Unity In-App Purchase Failed: " + order.FailureReason + " - " + order.Details);
    }

    private void OnPurchaseDeferred(DeferredOrder order)
    {
        Debug.Log("Unity In-App Purchase Deferred.");
    }

    private void OnPurchaseConfirmed(Order order)
    {
        if (order is FailedOrder failedOrder)
        {
            Debug.LogError("Unity IAP purchase confirmation failed: " + failedOrder.FailureReason + " - " + failedOrder.Details);
        }
    }

    private void OnDestroy()
    {
        if (controller == null)
        {
            return;
        }

        controller.OnStoreDisconnected -= OnStoreDisconnected;
        controller.OnProductsFetched -= OnProductsFetched;
        controller.OnProductsFetchFailed -= OnProductsFetchFailed;
        controller.OnPurchasesFetched -= OnPurchasesFetched;
        controller.OnPurchasesFetchFailed -= OnPurchasesFetchFailed;
        controller.OnPurchasePending -= OnPurchasePending;
        controller.OnPurchaseFailed -= OnPurchaseFailed;
        controller.OnPurchaseDeferred -= OnPurchaseDeferred;
        controller.OnPurchaseConfirmed -= OnPurchaseConfirmed;
    }

}
