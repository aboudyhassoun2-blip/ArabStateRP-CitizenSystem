using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace ArabStateRP
{
    /// <summary>
    /// واجهة المستخدم لتبديل أزياء شخصية المواطن في لعبة ArabState Rp
    /// التصميم: لوحة تحكم عمودية على يمين الشاشة مع أربعة أزرار واضحة
    /// </summary>
    public class CitizenUI : MonoBehaviour
    {
        [Header("مرجع مدير الشخصية")]
        public CitizenManager citizen;

        [Header="أزرار التبديل")]
        public Button btnCivilian;
        public Button btnArmy;
        public Button btnPolice;
        public Button btnDoctor;

        [Header("نصوص الأزرار (اختياري - إذا لم تُعين تُستخدم النصوص الافتراضية)")]
        public TextMeshProUGUI txtCivilian;
        public TextMeshProUGUI txtArmy;
        public TextMeshProUGUI txtPolice;
        public TextMeshProUGUI txtDoctor;

        [header("لوحة المعلومات")]
        public TextMeshProUGUI txtCurrentUniform;

        void Start()
        {
            // تعيين النصوص الافتراضية بالعربية
            if (txtCivilian != null) txtCivilian.text = "مواطن عادي";
            if (txtArmy != null) txtArmy.text = "جيش";
            if (txtPolice != null) txtPolice.text = "شرطة";
            if (txtDoctor != null) txtDoctor.text = "طبيب";

            // ربط الأزرار بالدوال
            if (btnCivilian != null)
                btnCivilian.onClick.AddListener(() => OnUniformClicked(UniformType.Civilian));
            if (btnArmy != null)
                btnArmy.onClick.AddListener(() => OnUniformClicked(UniformType.Army));
            if (btnPolice != null)
                btnPolice.onClick.AddListener(() => OnUniformClicked(UniformType.Police));
            if (btnDoctor != null)
                btnDoctor.onClick.AddListener(() => OnUniformClicked(UniformType.Doctor));

            // عرض الزي الحالي عند البداية
            UpdateInfoText(UniformType.Civilian);
        }

        private void OnUniformClicked(UniformType type)
        {
            if (citizen != null)
            {
                citizen.SetUniform(type);
                UpdateInfoText(type);
            }
        }

        private void UpdateInfoText(UniformType type)
        {
            if (txtCurrentUniform != null)
            {
                string arabicName = type switch
                {
                    UniformType.Civilian => "الزي الحالي: مواطن عادي",
                    UniformType.Army => "الزي الحالي: جيش",
                    UniformType.Police => "الزي الحالي: شرطة",
                    UniformType.Doctor => "الزي الحالي: طبيب",
                    _ => "الزي الحالي: غير محدد"
                };
                txtCurrentUniform.text = arabicName;
            }
        }
    }
}