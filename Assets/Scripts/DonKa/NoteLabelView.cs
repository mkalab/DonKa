using TMPro;
using UnityEngine;

namespace DonKa
{
    public class NoteLabelView : MonoBehaviour
    {
        [SerializeField] private TextMeshPro labelTMP;
        [SerializeField] private string fullLabelText;    
        [SerializeField] private string shortLabelText;   
        public void Apply(LabelVariant variant)
        {
            string type = variant == LabelVariant.Short ? shortLabelText : fullLabelText;
            if(labelTMP.text != type)
            {
                labelTMP.text = type;
            }

        }

        public void SetSortingOrder(int order)
        {
            labelTMP.sortingOrder = order;
        }
    }
}