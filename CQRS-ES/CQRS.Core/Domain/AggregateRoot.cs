using CQRS.Core.Events;

namespace CQRS.Core.Domain

{
    public abstract class AggregateRoot
    {
        public Guid _id;
        private readonly List<BaseEvent> _changes = new();
        public Guid Id
        {
            get { return _id; }
        }
        public int Version { get; set; } = -1;
        // Lấy danh sách các sự kiện chưa được lưu
        public IEnumerable<BaseEvent> GetUncommittedChanges()
        {
            return _changes;
        }
        private void ApplyChange(BaseEvent @event, bool isNew)
        {
            // Dùng Reflection để tìm một phương thức tên là "Apply" trong lớp hiện tại (ví dụ: PostAggregate)
            // Phương thức này phải nhận vào một tham số có kiểu trùng với kiểu của sự kiện được truyền vào.
            var method = this.GetType().GetMethod("Apply", new Type[] { @event.GetType() });
            if (method == null)
            {
                throw new ArgumentNullException(nameof(method), $"The Apply method was not found in the aggregate for {@event.GetType().Name} !");
            }
            // Gọi phương thức Apply đã tìm thấy trên instance aggregate hiện tại (this)
            // và truyền đối tượng sự kiện vào làm tham số.
            method.Invoke(this, new object[] { @event });
            if (isNew)
            {
                _changes.Add(@event);
            }
        }
        // Phát ra một sự kiện mới
        protected void RaiseEvent(BaseEvent @event)
        {
            // Gọi ApplyChange với isNew = true
            ApplyChange(@event, true);
        }
        public void ReplayEvents(IEnumerable<BaseEvent> events)
        {
            foreach (var @event in events)
            {
                ApplyChange(@event, false);
            }
        }

        public void MarkChangesAsCommitted()
        {
            _changes.Clear();
        }
    }
}