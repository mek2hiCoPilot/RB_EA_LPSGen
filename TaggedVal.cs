namespace RB_EA_LPSGen
{
    public class TaggedVal
    {
        /* Update a tagged value.
         * 
         * @param elem: the element, to work on
         * @param name: the name of the tag to be updated
         * @param value: the value, the tag shall be updated to
         * @param bCreate: if 'true', the tag will be created if not present.
         * @return: true if succesfull, false if not found.
         */
        public static bool update(EA.Element elem, string name, string value, bool bCreate, bool bUpdate )
        {
            EA.TaggedValue tag = (EA.TaggedValue)elem.TaggedValues.GetByName(name);
            
            if (value.Length > 0)
            {
                if (tag == null)
                {
                    // tag not present in element. Create one ?
                    if (bCreate)
                    {
                        tag = (EA.TaggedValue)elem.TaggedValues.AddNew(name, value);
                        // tag is in element. Update value.
                        tag.Value = value;
                        if (tag.Update())
                        {
                            return true;
                        }
                    }
                }

                if (bUpdate)
                {
                    if (tag != null)
                    {
                        tag.Value = value;
                        if (tag.Update())
                        {
                            return true;
                        }
                    }
                }
            }
            return true;
        }

        /* Update a tagged value if it has a dedicated value
         * 
         * @param elem: the element, to work on
         * @param name: the name of the tag to be updated
         * @param ifValue: update only if tag has this value
         * @param value: the value, the tag shall be updated to
         * @return: true if succesfull, false if not found.
         */
        public static bool updateIf(EA.Element elem, string name, string ifValue, string value)
        {
            EA.TaggedValue tag = (EA.TaggedValue)elem.TaggedValues.GetByName(name);
            if (tag != null)
            {
                if (tag.Value == ifValue)
                {
                    // tag has required value. Update
                    tag.Value = value;
                    if (tag.Update())
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /* Delete a tagged value.
         * 
         * @param elem: the element, where the tagged value should be deleted from
         * @param name: the name of the tag to be deleted.
         * @return: true if succesfull, false if not found.
         * 
         * Note: It seems the only way to delete a tag is by its reference to the collection. 
         *       Therefore we have to iterate over the references.
         */
        public static bool delete(EA.Element elem, string name)
        {
            short num = 0; ;
            EA.TaggedValue tag;
            // walk through all tagged values of this element
            while (num < elem.TaggedValues.Count)
            {
                tag = (EA.TaggedValue)elem.TaggedValues.GetAt(num);
                if (tag != null)
                {
                    if (tag.Name == name)
                    {
                        // found tag. delete and return
                        elem.TaggedValues.DeleteAt(num, true);
                        return true;
                    }
                }
                num++;
            }
            return false;
        }

        /* Rename a tagged value.
         * 
         * @param elem: the element, to work on
         * @param name: the name of the tag to be updated
         * @param newName: the new name of the tag
         * @return: true if succesfull, false if not found.
         */
        public static bool rename(EA.Element elem, string name, string newName)
        {
            EA.TaggedValue tag = (EA.TaggedValue)elem.TaggedValues.GetByName(name);
            if (tag != null)
            {
                tag.Name = newName;
                if (tag.Update())
                {
                    return true;
                }
            }
            return false;
        }
    }
}