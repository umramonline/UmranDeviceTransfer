using System.Collections.Generic;

namespace UmranDeviceTransfer.Core.Model
{
    public abstract class RequestValidation<T> : IRequestValidation
    {
        public IEnumerable<ValidationResult> Validate(object instance)
        {
            return Validate((T)instance);
        }

        public string TypeName
        {
            get { return typeof(T).FullName; }
        }

        public abstract IEnumerable<ValidationResult> Validate(T instance);
    }

    public interface IRequestValidation
    {
        IEnumerable<ValidationResult> Validate(object instance);
        string TypeName { get; }
    }

    public class ValidationResult
    {
        public string Message { get; set; }
        public ValidationTypeEnum ValidationType { get; set; }

        public static ValidationResult Create(string message,
            ValidationTypeEnum validationType = ValidationTypeEnum.Error)
        {
            return new ValidationResult
            {
                Message = message,
                ValidationType = validationType
            };
        }
    }

    public enum ValidationTypeEnum
    {
        Error,
        Info,
        Confirm
    }
}
