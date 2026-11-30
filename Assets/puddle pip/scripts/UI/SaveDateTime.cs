using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

namespace Fungus
{
    /// <summary>
    /// Sets the text property on a UI Text object and/or an Input Field object.
    /// </summary>
    [CommandInfo("UI", 
                 "Save Date Time", 
                 "Sets text properties on a UI Text object and/or an Input Field object to the current date and time.")]
    
    [AddComponentMenu("")]


    public class SaveDateTime : Command 
    {
        [Tooltip("Text object to set date on. Can be a UI Text, Text Field, or Text Mesh object.")]
        [SerializeField] protected GameObject targetTextObjectDate;

        [Tooltip("Text object to set time on. Can be a UI Text, Text Field, or Text Mesh object.")]
        [SerializeField] protected GameObject targetTextObjectTime;

        protected StringDataMulti currentDateTime;

        #region Public members

        public override void OnEnter()
        {
            System.DateTime dt = System.DateTime.Now;
            currentDateTime.Value = dt.ToString("yyyy-MM-dd HH:mm:ss");

            string currentDate = currentDateTime.Value.Substring(0, 10);
            string currentTime = currentDateTime.Value.Substring(11, 8);
            

            var flowchart = GetFlowchart();
            // string newText = flowchart.SubstituteVariables(currentDateTime.Value);
            
            if (targetTextObjectDate == null || targetTextObjectTime == null)
            {
                Continue();
                return;
            }

            int slot = flowchart.GetIntegerVariable("saveNum");

            switch(slot)
            {
                case 1:
                    flowchart.SetStringVariable("dateS1", currentDate);
                    flowchart.SetStringVariable("timeS1", currentTime);
                    break;

                case 2:
                    flowchart.SetStringVariable("dateS2", currentDate);
                    flowchart.SetStringVariable("timeS2", currentTime);
                    break;

                case 3:
                    flowchart.SetStringVariable("dateS3", currentDate);
                    flowchart.SetStringVariable("timeS3", currentTime);
                    break;

                case 4:
                    flowchart.SetStringVariable("dateS4", currentDate);
                    flowchart.SetStringVariable("timeS4", currentTime);
                    break;

                case 5:
                    flowchart.SetStringVariable("dateS5", currentDate);
                    flowchart.SetStringVariable("timeS5", currentTime);
                    break;
            }

            TextAdapter textAdapterDate = new TextAdapter();
            textAdapterDate.InitFromGameObject(targetTextObjectDate);

            if (textAdapterDate.HasTextObject())
            {
                textAdapterDate.Text = currentDate;
            }

            TextAdapter textAdapterTime = new TextAdapter();
            textAdapterTime.InitFromGameObject(targetTextObjectTime);

            if (textAdapterTime.HasTextObject())
            {
                textAdapterTime.Text = currentTime;
            }

            Continue();
        }
        
        public override string GetSummary()
        {
            if (targetTextObjectDate != null && targetTextObjectTime != null)
            {
                return targetTextObjectDate.name + " : " + currentDateTime.Value;
            }
            
            return "Error: No text object selected";
        }
        
        public override Color GetButtonColor()
        {
            return new Color32(235, 191, 217, 255);
        }

        public override bool HasReference(Variable variable)
        {
            return currentDateTime.stringRef == variable || base.HasReference(variable);
        }

        #endregion


        #region Editor caches
#if UNITY_EDITOR
        protected override void RefreshVariableCache()
        {
            base.RefreshVariableCache();

            var f = GetFlowchart();

            f.DetermineSubstituteVariables(currentDateTime, referencedVariables);
        }
#endif
        #endregion Editor caches
    }    
}