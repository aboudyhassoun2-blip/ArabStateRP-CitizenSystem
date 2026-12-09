using UnityEngine;
using UnityEngine.UI;

namespace ArabStateRP
{
    public class CitizenUI : MonoBehaviour
    {
        public CitizenManager citizen;

        public Button btnCivilian;
        public Button btnArmy;
        public Button btnPolice;
        public Button btnDoctor;

        void Start()
        {
            if (btnCivilian != null)
                btnCivilian.onClick.AddListener(() => citizen.SetUniform(UniformType.Civilian));
            if (btnArmy != null)
                btnArmy.onClick.AddListener(() => citizen.SetUniform(UniformType.Army));
            if (btnPolice != null)
                btnPolice.onClick.AddListener(() => citizen.SetUniform(UniformType.Police));
            if (btnDoctor != null)
                btnDoctor.onClick.AddListener(() => citizen.SetUniform(UniformType.Doctor));
        }
    }
}