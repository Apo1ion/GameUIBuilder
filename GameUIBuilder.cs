using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Универсальная настройка внешнего вида UI-элемента.
/// 
/// ВАЖНО:
/// В Unity цвет Image работает как tint.
/// То есть если у Image стоит картинка, а цвет сделать прозрачным,
/// картинка тоже станет прозрачной.
/// 
/// Поэтому здесь цвет, картинка и материал включаются отдельно.
/// </summary>
[System.Serializable]
public class UIVisualSettings
{
    [Header("Цвет")]
    [Tooltip("Включить влияние цвета на элемент. Если выключить, картинка не будет окрашиваться и не станет прозрачной из-за цвета.")]
    public bool useColor = true;

    [Tooltip("Цвет элемента. Работает только если Use Color включён.")]
    public Color color = Color.white;

    [Header("Картинка")]
    [Tooltip("Использовать картинку Sprite.")]
    public bool useSprite = false;

    [Tooltip("Картинка элемента. Работает только если Use Sprite включён.")]
    public Sprite sprite;

    [Header("Материал")]
    [Tooltip("Использовать материал.")]
    public bool useMaterial = false;

    [Tooltip("Материал элемента. Работает только если Use Material включён.")]
    public Material material;

    [Header("Тип отображения картинки")]
    [Tooltip("Если включено, картинка будет Sliced. Это удобно для рамок и панелей.")]
    public bool useSlicedImage = true;
}

/// <summary>
/// Настройки текста внутри поля числа.
/// </summary>
[System.Serializable]
public class UITextSettings
{
    [Header("Автоматический размер текста")]
    public bool useAutoSize = true;

    [Header("Размер текста")]
    public int fontSize = 28;
    public int minFontSize = 8;
    public int maxFontSize = 28;

    [Header("Позиция текста внутри поля")]
    public Vector2 textPosition = Vector2.zero;

    [Header("Отступы текста внутри поля")]
    public float paddingLeft = 0f;
    public float paddingRight = 0f;
    public float paddingTop = 0f;
    public float paddingBottom = 0f;

    [Header("Цвет текста")]
    public Color textColor = Color.white;
}

/// <summary>
/// Настройки одной кнопки.
/// 
/// Теперь каждая кнопка может:
/// - иметь своё имя;
/// - иметь свою позицию;
/// - иметь свой размер;
/// - иметь свой внешний вид;
/// - запускать отдельный прикреплённый скрипт.
/// </summary>
[System.Serializable]
public class UIButtonSettings
{
    [Header("Имя кнопки")]
    public string buttonName = "Button";

    [Header("Позиция кнопки внутри хотбара")]
    public Vector2 position = new Vector2(45f, -45f);

    [Header("Размер кнопки")]
    public Vector2 size = new Vector2(64f, 64f);

    [Header("Внешний вид кнопки")]
    public UIVisualSettings visual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.55f, 0.42f, 0.28f, 1f)
    };

    [Header("Скрипт, который запускает кнопка")]
    [Tooltip(
        "Сюда можно перетащить любой компонент-скрипт.\n" +
        "Например, скрипт TestButtonAction, который висит на объекте ButtonActions.\n\n" +
        "Важно: в этом скрипте должен быть public метод без параметров.\n" +
        "Имя метода задаётся ниже в Action Method Name."
    )]
    public MonoBehaviour actionScript;

    [Tooltip(
        "Имя метода, который будет вызван у Action Script.\n" +
        "По умолчанию Execute.\n\n" +
        "Пример метода в твоём скрипте:\n" +
        "public void Execute()\n" +
        "{\n" +
        "    Debug.Log(\"Кнопка сработала\");\n" +
        "}"
    )]
    public string actionMethodName = "Execute";

    [Tooltip("Писать сообщение в Console, если у кнопки не назначен Action Script.")]
    public bool logIfActionMissing = true;
}

/// <summary>
/// Настройки одного ресурса внутри выпадающего списка.
/// </summary>
[System.Serializable]
public class ResourceDropdownItemSettings
{
    [Header("Название ресурса внутри списка")]
    public string resourceName = "Дочерний ресурс";

    [Header("Стартовое число")]
    public string startValue = "0";

    [Header("Размер всей строки списка")]
    public Vector2 itemSize = new Vector2(190f, 46f);

    [Header("Внешний вид фона этой строки")]
    public UIVisualSettings itemBackgroundVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.22f, 0.15f, 0.08f, 0.95f)
    };

    [Header("Размер иконки в строке")]
    public Vector2 iconSize = new Vector2(40f, 40f);

    [Header("Внешний вид иконки в строке")]
    public UIVisualSettings iconVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.8f, 0.65f, 0.35f, 1f)
    };

    [Header("Размер поля числа в строке")]
    public Vector2 valueFieldSize = new Vector2(110f, 40f);

    [Header("Внешний вид поля числа в строке")]
    public UIVisualSettings valueFieldVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.1f, 0.08f, 0.05f, 0.9f)
    };

    [Header("Настройки текста числа в строке")]
    public UITextSettings textSettings = new UITextSettings
    {
        useAutoSize = true,
        fontSize = 24,
        minFontSize = 8,
        maxFontSize = 24
    };
}

/// <summary>
/// Настройки одного основного ресурса на верхнем хотбаре.
/// </summary>
[System.Serializable]
public class ResourceUISettings
{
    [Header("Название основного ресурса")]
    public string resourceName = "Ресурс";

    [Header("Группа ресурса")]
    public Vector2 groupPosition = new Vector2(120f, -45f);
    public Vector2 groupSize = new Vector2(210f, 60f);

    [Header("Иконка основного ресурса")]
    public Vector2 iconPosition = new Vector2(-65f, 0f);
    public Vector2 iconSize = new Vector2(48f, 48f);

    [Header("Внешний вид иконки основного ресурса")]
    public UIVisualSettings iconVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.8f, 0.65f, 0.35f, 1f)
    };

    [Header("Поле числа основного ресурса")]
    public Vector2 valueFieldPosition = new Vector2(35f, 0f);
    public Vector2 valueFieldSize = new Vector2(130f, 48f);

    [Header("Внешний вид поля числа основного ресурса")]
    public UIVisualSettings valueFieldVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.1f, 0.08f, 0.05f, 0.9f)
    };

    [Header("Стартовое значение основного ресурса")]
    public string startValue = "0";

    [Header("Настройки текста числа основного ресурса")]
    public UITextSettings textSettings = new UITextSettings
    {
        useAutoSize = true,
        fontSize = 28,
        minFontSize = 8,
        maxFontSize = 28
    };

    [Header("Выпадающий список")]
    public bool hasDropdown = false;

    public Vector2 dropdownPosition = new Vector2(0f, -70f);
    public Vector2 dropdownSize = new Vector2(210f, 120f);

    [Header("Внешний фон выпадающего списка")]
    public UIVisualSettings dropdownBackgroundVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.12f, 0.08f, 0.04f, 0.95f)
    };

    [Header("Внутренняя область выпадающего списка")]
    public UIVisualSettings dropdownContentAreaVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.16f, 0.10f, 0.05f, 0.95f)
    };

    [Header("Ресурсы внутри выпадающего списка")]
    public ResourceDropdownItemSettings[] dropdownItems;
}

/// <summary>
/// Главный скрипт создания интерфейса.
/// </summary>
public class GameUIBuilder : MonoBehaviour
{
    [Header("Canvas")]
    [SerializeField] private Canvas targetCanvas;

    [Header("Верхний хотбар")]
    [SerializeField] private float topLeft = 0f;
    [SerializeField] private float topRight = 0f;
    [SerializeField] private float topFromTop = 0f;
    [SerializeField] private float topHeight = 90f;

    [Header("Внешний вид верхнего хотбара")]
    [SerializeField]
    private UIVisualSettings topHotbarVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.18f, 0.12f, 0.08f, 0.85f)
    };

    [Header("Левый хотбар")]
    [SerializeField] private float leftFromLeft = 0f;
    [SerializeField] private float leftFromTop = 90f;
    [SerializeField] private float leftFromBottom = 0f;
    [SerializeField] private float leftWidth = 90f;

    [Header("Внешний вид левого хотбара")]
    [SerializeField]
    private UIVisualSettings leftHotbarVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.18f, 0.12f, 0.08f, 0.85f)
    };

    [Header("Правый хотбар")]
    [SerializeField] private float rightFromRight = 0f;
    [SerializeField] private float rightFromTop = 90f;
    [SerializeField] private float rightFromBottom = 0f;
    [SerializeField] private float rightWidth = 90f;

    [Header("Внешний вид правого хотбара")]
    [SerializeField]
    private UIVisualSettings rightHotbarVisual = new UIVisualSettings
    {
        useColor = true,
        color = new Color(0.18f, 0.12f, 0.08f, 0.85f)
    };

    [Header("Ресурсы верхнего хотбара")]
    [SerializeField]
    private ResourceUISettings[] resources =
    {
        new ResourceUISettings
        {
            resourceName = "Дерево",
            groupPosition = new Vector2(120f, -45f)
        },

        new ResourceUISettings
        {
            resourceName = "Камень",
            groupPosition = new Vector2(350f, -45f),
            hasDropdown = true,
            dropdownItems = new ResourceDropdownItemSettings[]
            {
                new ResourceDropdownItemSettings
                {
                    resourceName = "Металл",
                    startValue = "0"
                },
                new ResourceDropdownItemSettings
                {
                    resourceName = "Песчаник",
                    startValue = "0"
                }
            }
        },

        new ResourceUISettings
        {
            resourceName = "Еда",
            groupPosition = new Vector2(580f, -45f)
        },

        new ResourceUISettings
        {
            resourceName = "Золото",
            groupPosition = new Vector2(810f, -45f)
        }
    };

    [Header("Кнопки левого хотбара")]
    [SerializeField]
    private UIButtonSettings[] leftButtons =
    {
        new UIButtonSettings { buttonName = "Левая кнопка 1", position = new Vector2(45f, -45f) },
        new UIButtonSettings { buttonName = "Левая кнопка 2", position = new Vector2(45f, -120f) },
        new UIButtonSettings { buttonName = "Левая кнопка 3", position = new Vector2(45f, -195f) },
        new UIButtonSettings { buttonName = "Левая кнопка 4", position = new Vector2(45f, -270f) },
        new UIButtonSettings { buttonName = "Левая кнопка 5", position = new Vector2(45f, -345f) },
        new UIButtonSettings { buttonName = "Левая кнопка 6", position = new Vector2(45f, -420f) }
    };

    [Header("Кнопки правого хотбара")]
    [SerializeField]
    private UIButtonSettings[] rightButtons =
    {
        new UIButtonSettings { buttonName = "Правая кнопка 1", position = new Vector2(45f, -45f) },
        new UIButtonSettings { buttonName = "Правая кнопка 2", position = new Vector2(45f, -120f) },
        new UIButtonSettings { buttonName = "Правая кнопка 3", position = new Vector2(45f, -195f) },
        new UIButtonSettings { buttonName = "Правая кнопка 4", position = new Vector2(45f, -270f) },
        new UIButtonSettings { buttonName = "Правая кнопка 5", position = new Vector2(45f, -345f) },
        new UIButtonSettings { buttonName = "Правая кнопка 6", position = new Vector2(45f, -420f) }
    };

    [Header("Мигание кнопок")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private float flashDuration = 0.12f;

    private void Awake()
    {
        if (targetCanvas == null)
            targetCanvas = GetComponent<Canvas>();

        BuildUI();
    }

    private void BuildUI()
    {
        RectTransform canvasRect = targetCanvas.GetComponent<RectTransform>();

        GameObject topHotbar = CreatePanel("TopHotbar", canvasRect, topHotbarVisual);
        SetTopHotbarRect(topHotbar.GetComponent<RectTransform>());

        GameObject leftHotbar = CreatePanel("LeftHotbar", canvasRect, leftHotbarVisual);
        SetLeftHotbarRect(leftHotbar.GetComponent<RectTransform>());

        GameObject rightHotbar = CreatePanel("RightHotbar", canvasRect, rightHotbarVisual);
        SetRightHotbarRect(rightHotbar.GetComponent<RectTransform>());

        CreateTopResources(topHotbar.transform);
        CreateButtons(leftHotbar.transform, leftButtons);
        CreateButtons(rightHotbar.transform, rightButtons);
    }

    private GameObject CreatePanel(string name, RectTransform parent, UIVisualSettings visual)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(parent, false);

        ApplyVisual(panel.GetComponent<Image>(), visual);

        return panel;
    }

    /// <summary>
    /// Применяет внешний вид к Image.
    /// 
    /// Цвет, картинка и материал не зависят друг от друга.
    /// Если Use Color выключен, картинка не будет tint-оваться цветом.
    /// </summary>
    private void ApplyVisual(Image image, UIVisualSettings visual)
    {
        if (visual == null)
            return;

        if (visual.useSprite && visual.sprite != null)
        {
            image.sprite = visual.sprite;
            image.type = visual.useSlicedImage ? Image.Type.Sliced : Image.Type.Simple;
        }
        else
        {
            image.sprite = null;
            image.type = Image.Type.Simple;
        }

        if (visual.useMaterial && visual.material != null)
            image.material = visual.material;
        else
            image.material = null;

        if (visual.useColor)
            image.color = visual.color;
        else
            image.color = Color.white;
    }

    private void SetTopHotbarRect(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);

        rect.offsetMin = new Vector2(topLeft, -topFromTop - topHeight);
        rect.offsetMax = new Vector2(-topRight, -topFromTop);
    }

    private void SetLeftHotbarRect(RectTransform rect)
    {
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 0.5f);

        rect.offsetMin = new Vector2(leftFromLeft, leftFromBottom);
        rect.offsetMax = new Vector2(leftFromLeft + leftWidth, -leftFromTop);
    }

    private void SetRightHotbarRect(RectTransform rect)
    {
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 1f);
        rect.pivot = new Vector2(1f, 0.5f);

        rect.offsetMin = new Vector2(-rightFromRight - rightWidth, rightFromBottom);
        rect.offsetMax = new Vector2(-rightFromRight, -rightFromTop);
    }

    private void CreateTopResources(Transform parent)
    {
        for (int i = 0; i < resources.Length; i++)
            CreateResourceBlock(parent, resources[i]);
    }

    private void CreateResourceBlock(Transform parent, ResourceUISettings settings)
    {
        GameObject group = new GameObject(
            settings.resourceName + "_ResourceGroup",
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        group.transform.SetParent(parent, false);

        RectTransform groupRect = group.GetComponent<RectTransform>();
        groupRect.anchorMin = new Vector2(0f, 1f);
        groupRect.anchorMax = new Vector2(0f, 1f);
        groupRect.pivot = new Vector2(0.5f, 0.5f);
        groupRect.anchoredPosition = settings.groupPosition;
        groupRect.sizeDelta = settings.groupSize;

        Image clickArea = group.GetComponent<Image>();
        clickArea.color = new Color(1f, 1f, 1f, 0f);

        Button groupButton = group.GetComponent<Button>();
        DisableButtonColorChanges(groupButton, Color.white);

        GameObject icon = new GameObject(
            settings.resourceName + "_Icon",
            typeof(RectTransform),
            typeof(Image)
        );

        icon.transform.SetParent(group.transform, false);

        RectTransform iconRect = icon.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.anchoredPosition = settings.iconPosition;
        iconRect.sizeDelta = settings.iconSize;

        ApplyVisual(icon.GetComponent<Image>(), settings.iconVisual);

        GameObject field = new GameObject(
            settings.resourceName + "_ValueField",
            typeof(RectTransform),
            typeof(Image)
        );

        field.transform.SetParent(group.transform, false);

        RectTransform fieldRect = field.GetComponent<RectTransform>();
        fieldRect.anchorMin = new Vector2(0.5f, 0.5f);
        fieldRect.anchorMax = new Vector2(0.5f, 0.5f);
        fieldRect.pivot = new Vector2(0.5f, 0.5f);
        fieldRect.anchoredPosition = settings.valueFieldPosition;
        fieldRect.sizeDelta = settings.valueFieldSize;

        ApplyVisual(field.GetComponent<Image>(), settings.valueFieldVisual);

        CreateText(field.transform, settings.startValue, settings.textSettings);

        if (settings.hasDropdown)
        {
            GameObject dropdown = CreateDropdown(group.transform, settings);
            dropdown.SetActive(false);

            groupButton.onClick.AddListener(() =>
            {
                dropdown.SetActive(!dropdown.activeSelf);
            });
        }
    }

    private GameObject CreateDropdown(Transform parent, ResourceUISettings settings)
    {
        GameObject dropdown = new GameObject(
            settings.resourceName + "_Dropdown",
            typeof(RectTransform),
            typeof(Image)
        );

        dropdown.transform.SetParent(parent, false);

        RectTransform dropdownRect = dropdown.GetComponent<RectTransform>();
        dropdownRect.anchorMin = new Vector2(0.5f, 0.5f);
        dropdownRect.anchorMax = new Vector2(0.5f, 0.5f);
        dropdownRect.pivot = new Vector2(0.5f, 1f);
        dropdownRect.anchoredPosition = settings.dropdownPosition;
        dropdownRect.sizeDelta = settings.dropdownSize;

        ApplyVisual(dropdown.GetComponent<Image>(), settings.dropdownBackgroundVisual);

        GameObject contentArea = new GameObject(
            settings.resourceName + "_DropdownContentArea",
            typeof(RectTransform),
            typeof(Image)
        );

        contentArea.transform.SetParent(dropdown.transform, false);

        RectTransform contentRect = contentArea.GetComponent<RectTransform>();
        contentRect.anchorMin = Vector2.zero;
        contentRect.anchorMax = Vector2.one;
        contentRect.offsetMin = Vector2.zero;
        contentRect.offsetMax = Vector2.zero;

        ApplyVisual(contentArea.GetComponent<Image>(), settings.dropdownContentAreaVisual);

        VerticalLayoutGroup layout = contentArea.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(8, 8, 8, 8);
        layout.spacing = 6;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;

        if (settings.dropdownItems != null)
        {
            for (int i = 0; i < settings.dropdownItems.Length; i++)
                CreateDropdownItem(contentArea.transform, settings.dropdownItems[i]);
        }

        return dropdown;
    }

    private void CreateDropdownItem(Transform parent, ResourceDropdownItemSettings itemSettings)
    {
        GameObject item = new GameObject(
            itemSettings.resourceName + "_DropdownItem",
            typeof(RectTransform),
            typeof(Image)
        );

        item.transform.SetParent(parent, false);

        RectTransform itemRect = item.GetComponent<RectTransform>();
        itemRect.sizeDelta = itemSettings.itemSize;

        ApplyVisual(item.GetComponent<Image>(), itemSettings.itemBackgroundVisual);

        HorizontalLayoutGroup layout = item.AddComponent<HorizontalLayoutGroup>();
        layout.padding = new RectOffset(6, 6, 3, 3);
        layout.spacing = 8;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = false;
        layout.childControlHeight = false;

        GameObject icon = new GameObject(
            itemSettings.resourceName + "_Icon",
            typeof(RectTransform),
            typeof(Image)
        );

        icon.transform.SetParent(item.transform, false);

        RectTransform iconRect = icon.GetComponent<RectTransform>();
        iconRect.sizeDelta = itemSettings.iconSize;

        ApplyVisual(icon.GetComponent<Image>(), itemSettings.iconVisual);

        GameObject field = new GameObject(
            itemSettings.resourceName + "_ValueField",
            typeof(RectTransform),
            typeof(Image)
        );

        field.transform.SetParent(item.transform, false);

        RectTransform fieldRect = field.GetComponent<RectTransform>();
        fieldRect.sizeDelta = itemSettings.valueFieldSize;

        ApplyVisual(field.GetComponent<Image>(), itemSettings.valueFieldVisual);

        CreateText(field.transform, itemSettings.startValue, itemSettings.textSettings);
    }

    private void CreateButtons(Transform parent, UIButtonSettings[] buttons)
    {
        if (buttons == null)
            return;

        for (int i = 0; i < buttons.Length; i++)
            CreateUIButton(parent, buttons[i]);
    }

    private void CreateUIButton(Transform parent, UIButtonSettings settings)
    {
        GameObject obj = new GameObject(
            settings.buttonName,
            typeof(RectTransform),
            typeof(Image),
            typeof(Button)
        );

        obj.transform.SetParent(parent, false);

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = settings.position;
        rect.sizeDelta = settings.size;

        Image img = obj.GetComponent<Image>();
        ApplyVisual(img, settings.visual);

        Button btn = obj.GetComponent<Button>();
        btn.targetGraphic = img;

        DisableButtonColorChanges(btn, GetButtonSafeColor(settings.visual));

        btn.onClick.AddListener(() =>
        {
            Debug.Log("Кнопка нажата: " + settings.buttonName);

            // Кнопка коротко мигает.
            StartCoroutine(Flash(img));

            // После нажатия запускаем прикреплённый скрипт, если он назначен.
            RunButtonAction(settings);
        });
    }

    /// <summary>
    /// Запускает скрипт, который прикреплён к конкретной кнопке.
    /// 
    /// Как пользоваться:
    /// 1. Создай любой скрипт, например TestButtonAction.
    /// 2. Внутри него сделай public метод без параметров:
    /// 
    /// public void Execute()
    /// {
    ///     Debug.Log("Кнопка сработала");
    /// }
    /// 
    /// 3. Повесь этот скрипт на любой GameObject.
    /// 4. В GameUIBuilder у нужной кнопки найди поле Action Script.
    /// 5. Перетащи туда компонент этого скрипта.
    /// 6. В Action Method Name напиши Execute.
    /// 
    /// Почему используется SendMessage:
    /// так можно запускать разные скрипты,
    /// не создавая для каждого отдельный тип поля.
    /// </summary>
    private void RunButtonAction(UIButtonSettings settings)
    {
        if (settings.actionScript == null)
        {
            if (settings.logIfActionMissing)
            {
                Debug.Log(
                    "У кнопки " + settings.buttonName +
                    " не назначен Action Script. Это не ошибка, если кнопка пока без действия."
                );
            }

            return;
        }

        if (string.IsNullOrWhiteSpace(settings.actionMethodName))
        {
            Debug.LogWarning(
                "У кнопки " + settings.buttonName +
                " пустое поле Action Method Name. Метод не был вызван."
            );

            return;
        }

        // SendMessage вызывает метод по имени.
        // DontRequireReceiver значит: если метода нет,
        // Unity не выбросит ошибку, но действие просто не сработает.
        settings.actionScript.SendMessage(
            settings.actionMethodName,
            SendMessageOptions.DontRequireReceiver
        );
    }

    /// <summary>
    /// Возвращает безопасный цвет для состояний кнопки.
    /// Если цвет выключен, используем белый,
    /// чтобы Button не tint-овал картинку.
    /// </summary>
    private Color GetButtonSafeColor(UIVisualSettings visual)
    {
        if (visual != null && visual.useColor)
            return visual.color;

        return Color.white;
    }

    private void DisableButtonColorChanges(Button button, Color baseColor)
    {
        ColorBlock cb = button.colors;
        cb.normalColor = baseColor;
        cb.highlightedColor = baseColor;
        cb.pressedColor = baseColor;
        cb.selectedColor = baseColor;
        cb.disabledColor = Color.gray;
        cb.colorMultiplier = 1f;
        cb.fadeDuration = 0f;
        button.colors = cb;
    }

    private void CreateText(Transform parent, string value, UITextSettings settings)
    {
        GameObject textObject = new GameObject(
            "ValueText",
            typeof(RectTransform),
            typeof(TextMeshProUGUI)
        );

        textObject.transform.SetParent(parent, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(settings.paddingLeft, settings.paddingBottom);
        textRect.offsetMax = new Vector2(-settings.paddingRight, -settings.paddingTop);
        textRect.anchoredPosition += settings.textPosition;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.color = settings.textColor;
        text.alignment = TextAlignmentOptions.Center;
        text.enableAutoSizing = settings.useAutoSize;

        if (settings.useAutoSize)
        {
            text.fontSizeMin = settings.minFontSize;
            text.fontSizeMax = settings.maxFontSize;
            text.fontSize = settings.maxFontSize;
        }
        else
        {
            text.fontSize = settings.fontSize;
        }

        text.overflowMode = TextOverflowModes.Truncate;
    }

    private IEnumerator Flash(Image img)
    {
        Color oldColor = img.color;

        img.color = flashColor;

        yield return new WaitForSeconds(flashDuration);

        img.color = oldColor;
    }
}