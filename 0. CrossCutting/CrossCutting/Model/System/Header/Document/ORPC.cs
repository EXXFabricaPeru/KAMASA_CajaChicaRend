using Exxis.Addon.RegistroCompCCRR.CrossCutting.Code.Attributes;
using Exxis.Addon.RegistroCompCCRR.CrossCutting.Code.Models;
using Exxis.Addon.RegistroCompCCRR.CrossCutting.Model.System.Detail.DocumentLine;
using SAPbobsCOM;
using System;


namespace Exxis.Addon.RegistroCompCCRR.CrossCutting.Model.System.Header.Document
{
    [Serializable]
    [SAPObject(BoObjectTypes.oPurchaseCreditNotes)]
    public class ORPC : SAPDocument<RPC1>
    {
        public bool IsItem { get; set; }

        public bool IsService { get; set; }
    }
}
