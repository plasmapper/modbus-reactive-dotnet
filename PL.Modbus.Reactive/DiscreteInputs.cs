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
    /// Represents observable discrete inputs in the Modbus device memory.
    /// </summary>
    public class DiscreteInputs : IObservable<List<bool>>, IRefreshable, IAsyncRefreshable, IDisposable
    {
        private readonly Subject<List<bool>> _subject = new Subject<List<bool>>();
        private readonly ISubject<List<bool>> _synchronizedSubject;
        private readonly ushort _count;
        private bool _disposed;

        /// <summary>
        /// Initializes a new instance of the DiscreteInputs class.
        /// </summary>
        /// <param name="client">Modbus client.</param>
        /// <param name="address">First discrete input address.</param>
        /// <param name="count">Number of discrete inputs.</param>
        public DiscreteInputs(IClient client, ushort address, ushort count)
        {
            if (address + count > 0x10000)
                throw new ArgumentException("Discrete input address range should be inside 0..65535.");

            Client = client;
            Address = address;
            _count = count;
            _synchronizedSubject = Subject.Synchronize(_subject);
        }

        /// <summary>
        /// Gets the Modbus client.
        /// </summary>
        public IClient Client { get; private set; }

        /// <summary>
        /// Gets the first discrete input address.
        /// </summary>
        public ushort Address { get; private set; }

        /// <summary>
        /// Gets the number of discrete inputs. The base implementation returns the number passed to the constructor. Override it in a derived
        /// class to return a number that depends on runtime client state, such as the device firmware version.
        /// </summary>
        public virtual ushort Count => _count;

        /// <inheritdoc />
        public void Refresh()
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().FullName);

            var count = Count;
            if (Address + count > 0x10000)
                throw new InvalidOperationException("Discrete input address range should be inside 0..65535.");
            if (count == 0)
                return;

            _synchronizedSubject.OnNext(Client.ReadDiscreteInputs(Address, count));
        }

        /// <inheritdoc />
        public async Task RefreshAsync(CancellationToken cancellationToken = default)
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().FullName);

            var count = Count;
            if (Address + count > 0x10000)
                throw new InvalidOperationException("Discrete input address range should be inside 0..65535.");
            if (count == 0)
                return;

            _synchronizedSubject.OnNext(await Client.ReadDiscreteInputsAsync(Address, count, cancellationToken).ConfigureAwait(false));
        }

        /// <inheritdoc />
        public IDisposable Subscribe(IObserver<List<bool>> observer) => _synchronizedSubject.DistinctUntilChanged(ListEqualityComparer<bool>.Instance).Subscribe(observer);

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
