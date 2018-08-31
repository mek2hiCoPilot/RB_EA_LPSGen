using System.Windows.Forms;

namespace RB_EA_LPSGen
{
    public class MaintainTags : EATreeWalk
    {
        EA.Repository curRepo;      // the repo to work on. Needs to be given on instanciation

        public enum enChoice
        {
            Nothing,
            Create,
            Update,
            UpdateIf,
            Delete,
            Rename,
        }

        struct MaintainData
        {
            public enChoice Choice;
            public int elemntsChanged;
            public string Tag;              // name of tag to work on
            public string RenameTag;        // name tag should be renamed to
            public string CreateVal;        // value new tag shall get
            public string UpdateVal;        // value tag gets updated to
            public string UpdateIfVal;      // value, tag must have to be updated
        }
        MaintainData maintainOp;

        public MaintainTags(EA.Repository Repository)
        {
            this.curRepo = Repository;
        }
        /* Maintain tagged values.
         * This function offers to create, update, delete and rename tagged values.
         * 
         * @param Repository: the EA repository to work on.
         */
        public void doIt()
        {

            // get current selected pkg
            EA.Package pkg;
            pkg = this.curRepo.GetTreeSelectedPackage();
            if (pkg != null)
            {
                // show tag maintenance dialog
                MaintainTagForm dialogMaintain = new MaintainTagForm();
                dialogMaintain.setStart(pkg.Name);
                if (dialogMaintain.ShowDialog() == DialogResult.OK)
                {
                    // user has pressed start in dialog. Let's go ...
                    maintainOp.elemntsChanged = 0;
                    maintainOp.Tag = dialogMaintain.getTag();
                    maintainOp.Choice = dialogMaintain.getChoice();
                    maintainOp.RenameTag = dialogMaintain.getRenameTag();
                    maintainOp.CreateVal = dialogMaintain.getCreateVal();
                    maintainOp.UpdateVal = dialogMaintain.getUpdateVal();
                    maintainOp.UpdateIfVal = dialogMaintain.getUpdateIfVal();

                    // walk recursively through the pkg tree and do work on elemnts via delegeate.
                    ProcessAllPkgs(pkg);

                    // raise some information dialog
                    switch (maintainOp.Choice)
                    {
                        case enChoice.Create: // Create
                            MessageBox.Show(string.Format("Created {0} '{1}' with value '{2}'.",
                                    maintainOp.elemntsChanged, maintainOp.Tag, maintainOp.CreateVal));
                            break;
                        case enChoice.Update: // Update
                        case enChoice.UpdateIf:
                            MessageBox.Show(string.Format("Updated {0} '{1}' tags to '{2}'.",
                                    maintainOp.elemntsChanged, maintainOp.Tag, maintainOp.UpdateVal));
                            break;
                        case enChoice.Delete: // Delete
                            MessageBox.Show(string.Format("Deleted {0} '{1}' tags.",
                                    maintainOp.elemntsChanged, maintainOp.Tag));
                            break;
                        case enChoice.Rename: // Rename
                            MessageBox.Show(string.Format("Renamed {0} '{1}' tags to '{2}'.",
                                    maintainOp.elemntsChanged, maintainOp.Tag, maintainOp.RenameTag));
                            break;
                        default:
                            break;
                    }

                }
            }
            else
            {
                MessageBox.Show("Please select a package as start!");
            }
        }

        public override void doWithConnector(EA.Connector theConnector)
        {
        }

        public override void doWithElem(EA.Element elem)
        {
            bool bRet = false;
            switch (maintainOp.Choice)
            {
                case enChoice.Create: // Create
                    bRet = TaggedVal.update(elem, maintainOp.Tag, maintainOp.CreateVal, true, false);
                    break;
                case enChoice.Update: // Update
                    bRet = TaggedVal.update(elem, maintainOp.Tag, maintainOp.UpdateVal, false, true);
                    break;
                case enChoice.UpdateIf: // Update If
                    bRet = TaggedVal.updateIf(elem, maintainOp.Tag, maintainOp.UpdateIfVal, maintainOp.UpdateVal);
                    break;
                case enChoice.Delete: // Delete
                    bRet = TaggedVal.delete(elem, maintainOp.Tag);
                    break;
                case enChoice.Rename: // Rename
                    bRet = TaggedVal.rename(elem, maintainOp.Tag, maintainOp.RenameTag);
                    break;
                default:
                    break;
            }

            if (bRet)
            {
                maintainOp.elemntsChanged++;
            }
        }

        public override void doWritePkgInfo(EA.Package pkg)
        {
        }

        public override void doWithPkg(EA.Package pkg)
        {     // nothing to do here ...
        }
    }
}