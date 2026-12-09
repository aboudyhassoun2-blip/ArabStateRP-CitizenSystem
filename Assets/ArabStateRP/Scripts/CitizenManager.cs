using UnityEngine;

namespace ArabStateRP
{
    public enum UniformType
    {
        Civilian,  // مواطن عادي
        Army,      // جيش
        Police,    // شرطة
        Doctor     // طبيب
    }

    public class CitizenManager : MonoBehaviour
    {
        [Header("أجزاء الشخصية (اسحبها من Inspector)")]
        public GameObject baseBody;
        public GameObject armyUniform;
        public GameObject policeUniform;
        public GameObject doctorUniform;

        [Header("المواد (Materials)")]
        public Material civilianMaterial;
        public Material armyMaterial;
        public Material policeMaterial;
        public Material doctorMaterial;

        [Header("التحكم في الحركة")]
        public Animator animator;

        private UniformType currentUniform = UniformType.Civilian;

        void Start()
        {
            SetUniform(UniformType.Civilian);
        }

        /// <summary>
        /// تغيير الزي للشخصية
        /// </summary>
        public void SetUniform(UniformType type)
        {
            currentUniform = type;
            HideAllUniforms();

            switch (type)
            {
                case UniformType.Civilian:
                    ShowObject(baseBody);
                    ApplyMaterial(baseBody, civilianMaterial);
                    break;
                case UniformType.Army:
                    ShowObject(armyUniform);
                    ApplyMaterial(armyUniform, armyMaterial);
                    break;
                case UniformType.Police:
                    ShowObject(policeUniform);
                    ApplyMaterial(policeUniform, policeMaterial);
                    break;
                case UniformType.Doctor:
                    ShowObject(doctorUniform);
                    ApplyMaterial(doctorUniform, doctorMaterial);
                    break;
            }

            Debug.Log($"[ArabState RP] الزي الحالي: {type}");
        }

        private void HideAllUniforms()
        {
            HideObject(baseBody);
            HideObject(armyUniform);
            HideObject(policeUniform);
            HideObject(doctorUniform);
        }

        private void ShowObject(GameObject obj)
        {
            if (obj != null) obj.SetActive(true);
        }

        private void HideObject(GameObject obj)
        {
            if (obj != null) obj.SetActive(false);
        }

        private void ApplyMaterial(GameObject obj, Material mat)
        {
            if (obj == null || mat == null) return;
            var renderers = obj.GetComponentsInChildren<Renderer>();
            foreach (var r in renderers)
                r.material = mat;
        }

        /// <summary>
        /// تشغيل رسوم متحركة بسيطة (مثال: idle, walk, run)
        /// </summary>
        public void PlayAnimation(string triggerName)
        {
            if (animator != null)
                animator.SetTrigger(triggerName);
        }
    }
}