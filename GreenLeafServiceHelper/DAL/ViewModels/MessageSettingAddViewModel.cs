using System;
using System.Collections.Generic;
using System.Text;

namespace GreenLeafServiceHelper.ViewModels
{
    public class MessageSettingAddViewModel: BaseViewModel
    {
        public MessageSettingAddViewModel()
        {
            Actions = new List<MessageSettingActionViewModel>();
        }
        public string TableName { get; set; }
        public List<MessageSettingActionViewModel> Actions { get; set; }
    }
    public class MessageSettingActionViewModel
    {
        public ValueAndId Action { get; set; }
        public List<PropertyValue> Mobiles { get; set; }
    }
    public class ValueAndId
    {
        public long Id { get; set; }
        public string Name { get; set; }
    }
    public class PropertyValue
    {
        public string PropertyName { get; set; }
        public string NameToShow { get; set; }
        public bool IsChecked { get; set; }
        public string Message { get; set; }
        public bool DefaultMessage { get; set; } = true;
    }
    public class MessageSettingSaveViewModel
    {
        public MessageSettingSaveViewModel()
        {
            Actions = new List<MessageSettingActionsViewModel>();
        }
        public string TableName { get; set; }
        public List<MessageSettingActionsViewModel> Actions { get; set; }
    }
    public class MessageSettingActionsViewModel
    {
        public MessageSettingActionsViewModel()
        {
            SendToWhom = new List<MessageSendToWhomViewModel>();
        }
        public long ActionId { get; set; }
        public List<MessageSendToWhomViewModel> SendToWhom { get; set; }
    }
    public class MessageSendToWhomViewModel
    {
        public string Property { get; set; }
        public string Message { get; set; }
        public bool DefaultMessage { get; set; } = true;
    }
}
