
using System.Windows.Controls;
using System.Windows;

namespace GP_GCP_GUC.View
{
    public class RecipeParaTemplateSelector : DataTemplateSelector
    {
        public override DataTemplate
            SelectTemplate(object item, DependencyObject container)
        {
            FrameworkElement element = container as FrameworkElement;

            if (element != null && item != null && item is ProcessProgramItemParameter)
            {
                ProcessProgramItemParameter taskitem = item as ProcessProgramItemParameter;

                if (taskitem.Value.ObjectType == QSACTIVEXLib.SECSII_DATA_TYPE.BOOLEAN_TYPE)
                    return element.FindResource("Boolean") as DataTemplate;
                else
                    return element.FindResource("Numeric") as DataTemplate;

            }

            return null;
        }
    }
}
