using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DesignPatterns.Observer
{
    public class CountObserver : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI countText1;
        [SerializeField] TextMeshProUGUI countText2;
        [SerializeField] float Count1 = 0;
        [SerializeField] float Count2 = 0;
        [SerializeField] ButtonSubject subjectToObserve;
        [SerializeField] ButtonSubject subjectToObserve2;


        void Start()
        {
            Count1 = 0;
            Count2 = 0;
            if (subjectToObserve != null)
            {
                subjectToObserve.Clicked += OnThingHappened;
                subjectToObserve2.Clicked += OnThingHappened;
            }
        }

        private void OnThingHappened(ButtonSubject subject)
        {
            Count1++;
            Count2++;
            countText1.text = Count1.ToString();
            countText2.text = Count2.ToString();
        }
    }
}
