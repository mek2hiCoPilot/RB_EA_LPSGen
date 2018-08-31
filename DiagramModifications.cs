using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    /********************************************************************************
     * Class to handle EA styles from objects (color, font, ...) 
     ********************************************************************************/
    public class ObjectStyle
    {
        public Color BackgroundColor;
        public Color FontColor;
        public Color LineColor;
        public decimal LineWidth;

        /* Get EA suitable style
         * @return style string, suitable to use with EA
        */
        public string getEAStyle() {
            string EAStyle = "";

            EAStyle += string.Format("BCol={0};", convertColor( BackgroundColor ));
            EAStyle += string.Format("BFol={0};", convertColor( FontColor ));
            EAStyle += string.Format("LCol={0};", convertColor( LineColor ));
            EAStyle += string.Format("LWth={0};", LineWidth);
            return EAStyle;
        }
        
        /* Convert color to EA style
         * EA expects collor as Blue, Green, Red (oposed to RGB, which Color type can deliver)
         * @param: Color col - the windows color definition
         * @return: int - an int containing BGR color definition.
         */
        private int convertColor(Color col) 
        {
            int EACol = 0;
            EACol |= col.B << 16;
            EACol |= col.G << 8;
            EACol |= col.R;
            return EACol;
        }
    }
    /********************************************************************************
     * Class to handle rules to modify objects 
     ********************************************************************************/
    public class ObjectRule
    {
        public int num;         // rule number (1 = "Has Tag", 2 = "If Tag xxx has value yyy")
        public string Tag;      // tag name
        public string Value;    // given value of tag
    }

    /********************************************************************************
     * Class to handle diagram modifications (like colorize)
     ********************************************************************************/
    public class DiagramModifications
    {
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation
        ObjectStyle defaultStyle;   // carry the default style to use on init
        
        // CTOR
        public DiagramModifications(EA.Repository repo)
        {
            curRepo = repo;
            defaultStyle = new ObjectStyle();   // create a default style for dialog
            defaultStyle.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#FFFF66");
            defaultStyle.FontColor = System.Drawing.ColorTranslator.FromHtml( "#000000" );
            defaultStyle.LineColor = System.Drawing.ColorTranslator.FromHtml("#000000");
            defaultStyle.LineWidth = 1;
        }
        // Colorize a diagram
        public void color()
        {
            EA.Diagram diag;
            diag = curRepo.GetCurrentDiagram();     // get current selected diagram
            
            if (diag != null)
            {
                // show diagram modifications dialog
                DiagramModificationForm colorForm = new DiagramModificationForm(defaultStyle);
                colorForm.setDiagram(diag.Name);        // forward diagram name to dialog
                if (colorForm.ShowDialog() == DialogResult.OK)
                {
                    // dialog closed. Fetch data from dialog
                    ObjectStyle newStyle = colorForm.getStyle();
                    ObjectRule newRule = colorForm.getRule();

                    // iterate over diagram objects
                    foreach (EA.DiagramObject diagObj in diag.DiagramObjects)
                    {
                        EA.Element elem;
                        // get elemt, from current diagram object
                        elem = curRepo.GetElementByID(diagObj.ElementID);
                        // try to find given tagged value in element
                        EA.TaggedValue tag = (EA.TaggedValue)elem.TaggedValues.GetByName(newRule.Tag);
                        if (tag != null)
                        {
                            // elemant has the given tagged value
                            if (newRule.num == 1 || (newRule.num == 2 && tag.Value == newRule.Value))
                            {
                                // change style for this element in diagram
                                diagObj.Style = newStyle.getEAStyle();
                                diagObj.Update();
                            }
                        }
                    }
                    curRepo.ReloadDiagram(diag.DiagramID);
                }
            }
            else{
                MessageBox.Show("Error, a diagram needs to be selected !", "Color diagram", MessageBoxButtons.OKCancel, MessageBoxIcon.Asterisk);
            }
        }
    }
}
