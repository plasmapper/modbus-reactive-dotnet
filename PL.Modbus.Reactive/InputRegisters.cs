using System;
using System.Collections.Generic;
using System.Reactive.Linq;
using System.Reactive.Subjects;
using System.Threading;
using System.Threading.Tasks;
using PL.Reactive;

namespace PL.Modbus.Reactive
{
    /// <summary>
    /// Represents observable input registers in the Modbus device memory.
    /// </summary>
    public class InputRegisters : IObservable<List<ushort>>, IRefreshable, IAsyncRefreshable, IDisposable
    {
        private readonly Subject<List<ushort>> _subject = new Subject<List<ushort>>();
        private readonly ISubject<List<ushort>> _synchronizedSubject;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the InputRegisters class.
        /// </summary>
        /// <param name="client">Modbus client.</param>
        /// <param name="address">First input register address.</param>
        /// <param name="count">Number of input registers.</param>
        public InputRegisters(IClient client, ushort address, ushort count)
        {
            if (count == 0)
                throw new ArgumentOutOfRangeException(nameof(count));
            if (address + count > 0x10000)
                throw new ArgumentException("Input register address range should be inside 0..65535.");

            Client = client;
            Address = address;
            Count = count;
            _synchronizedSubject = Subject.Synchronize(_subject);
        }

        /// <summary>
        /// Gets the Modbus client.
        /// </summary>
        public IClient Client { get; private set; }

        /// <summary>
        /// Gets the first input register address.
        /// </summary>
        public ushort Address { get; private set; }

        /// <summary>
        /// Gets the number of input registers.
        /// </summary>
        public ushort Count { get; private set; }

        /// <inheritdoc />
        public void Refresh()
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().FullName);

            _synchronizedSubject.OnNext(Client.ReadInputRegisters(Address, Count));
        }

        /// <inheritdoc />
        public async Task RefreshAsync(CancellationToken cancellationToken = default)
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().FullName);

            _synchronizedSubject.OnNext(await Client.ReadInputRegistersAsync(Address, Count, cancellationToken).ConfigureAwait(false));
        }

        /// <inheritdoc />
        public IDisposable Subscribe(IObserver<List<ushort>> observer) => _synchronizedSubject.DistinctUntilChanged(ListEqualityComparer<ushort>.Instance).Subscribe(observer);

        /// <inheritdoc />
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        /// <param name="disposing">Indicates whether the method call comes from a Dispose method (true) or from a finalizer (false).</param>
        protected virtual void Dispose(bool disposing)
        {
            if (_disposed)
                return;

            if (disposing)
            {
                _synchronizedSubject.OnCompleted();
                _subject.Dispose();
            }

            _disposed = true;
        }
    }
}
