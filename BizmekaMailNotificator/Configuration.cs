using System.Configuration.Annotation;

namespace BizmekaMailNotificator
{
    public sealed class Configuration
    {
        [Property(PropertyType.STRING, required: true)]
        public string UserName { get; set; } = null!;

        [Property(PropertyType.STRING, required: true)]
        public string Password { get; set; } = null!;

        [Property(PropertyType.STRING, required: false, DefaultValue = "0 * * * * ?")]
        public string SyncScheduleExpression { get; set; } = null!;
    }
}
