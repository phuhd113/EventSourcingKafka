using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CQRS.Core.Consumers
{
    public interface IEventConsumer
    {
        // Bắt đầu lắng nghe các thông điệp từ một topic cụ thể.
        void Consume(string topic);
    }
}
