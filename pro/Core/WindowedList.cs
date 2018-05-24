using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Peach.Pro.Core
{
	/// <summary>
	/// List that only returns with in a specific time window.
	/// For example, if messages with a timestamp are added to the list
	/// with a Window of 10 seconds, during enumeration of the list only
	/// items added during the last 10 seconds.
	/// 
	/// List also contains a "pause" feature to pause the window prior to retreval.
	/// This is usefull for monitors that want to pause additions.
	/// </summary>
	/// <typeparam name="T"></typeparam>
	public class WindowedList<T> : IList<T>
	{
		private IList<T> _listImplementation;
		private long _timeWindowTicks = 0L;
		private TimeSpan _timeWindow;

		public delegate long ReturnimestampForItem(T item);

		/// <summary>
		/// Window of time to keep a history for.
		/// Only items with a timestamp in the window will be kept.
		/// </summary>
		public TimeSpan TimeWindow {
			get
			{
				return _timeWindow;
			}
			set
			{
				_timeWindowTicks = value.Ticks;
				_timeWindow = value;
			}
		}

		/// <summary>
		/// Function that returns timestamp in Ticks for an item.
		/// </summary>
		public ReturnimestampForItem GetTimestampForItem { get; set; }

		/// <summary>
		/// Construct a new WindowedList wrapping an existin List
		/// </summary>
		/// <param name="list"></param>
		public WindowedList(IList<T> list)
		{
			_listImplementation = list;
		}

		public void ResetTimeWindow()
		{

		}

		/// <summary>
		/// Pausing a time window keeps the window that will be returned static.
		/// New additions will be added, but not returned until unpaused.
		/// Calling GetEnumerator will unpause the window.
		/// </summary>
		public void PauseTimeWindow()
		{

		}

		#region IList

		public IEnumerator<T> GetEnumerator()
		{
			// TODO
			return _listImplementation.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			// TODO
			return ((IEnumerable) _listImplementation).GetEnumerator();
		}

		public void Add(T item)
		{
			_listImplementation.Add(item);
		}

		public void Clear()
		{
			_listImplementation.Clear();
		}

		public bool Contains(T item)
		{
			return _listImplementation.Contains(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			_listImplementation.CopyTo(array, arrayIndex);
		}

		public bool Remove(T item)
		{
			return _listImplementation.Remove(item);
		}

		public int Count
		{
			get { return _listImplementation.Count; }
		}

		public bool IsReadOnly
		{
			get { return _listImplementation.IsReadOnly; }
		}

		public int IndexOf(T item)
		{
			return _listImplementation.IndexOf(item);
		}

		public void Insert(int index, T item)
		{
			_listImplementation.Insert(index, item);
		}

		public void RemoveAt(int index)
		{
			_listImplementation.RemoveAt(index);
		}

		public T this[int index]
		{
			get { return _listImplementation[index]; }
			set { _listImplementation[index] = value; }
		}

		#endregion
	}
}
