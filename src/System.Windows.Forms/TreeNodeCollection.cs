using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace System.Windows.Forms
{

#pragma warning disable CS8767
    public class TreeNodeCollection : IList
    {
        private readonly ITreeNodeOrTreeView _owner;
        private readonly ArrayList _innerList = new ArrayList();

        internal TreeNodeCollection(ITreeNodeOrTreeView owner)
        {
            _owner = owner;
        }

        internal ITreeNodeOrTreeView Owner => _owner;

        public TreeNode Add(string text)
        {
            TreeNode node = new TreeNode(text);
            Add(node);
            return node;
        }

        public int Add(object? value)
        {
            if (value is TreeNode node)
            {
                int index = _innerList.Add(node);
                node._parent = Owner;

                if (Owner.IsNativeHandleCreated)
                {
                    node.EnsureNativeItem();
                }

                return index;
            }
            throw new ArgumentException("Value must be a TreeNode");
        }

        public void AddRange(params TreeNode[] nodes)
        {
            foreach (var node in nodes)
            {
                Add(node);
            }
        }
        public void Clear()
        {
            foreach (TreeNode node in _innerList)
            {
                RemoveNodeCore(node);
            }
            _innerList.Clear();
        }

        public bool Contains(object? value) => _innerList.Contains(value);
        public int IndexOf(object? value) => _innerList.IndexOf(value);

        public void Insert(int index, object? value)
        {
            if (value is TreeNode node)
            {
                _innerList.Insert(index, node);
                node._parent = Owner;

                if (Owner.IsNativeHandleCreated)
                {
                    node.EnsureNativeItem();
                }
            }
            else
            {
                throw new ArgumentException("Value must be a TreeNode");
            }
        }

        public void Remove(object? value)
        {
            if (value is TreeNode node)
            {
                int index = IndexOf(node);
                if (index != -1)
                {
                    RemoveAt(index);
                }
            }
        }

        public void RemoveAt(int index)
        {
            TreeNode node = (TreeNode)_innerList[index]!;
            RemoveNodeCore(node);
            _innerList.RemoveAt(index);
        }

        public TreeNode this[int index]
        {
            get => (TreeNode)_innerList[index]!;
            set
            {
                TreeNode oldNode = (TreeNode)_innerList[index]!;
                RemoveNodeCore(oldNode);

                _innerList[index] = value;
                value._parent = Owner;

                if (Owner.IsNativeHandleCreated)
                {
                    value.EnsureNativeItem();
                }
            }
        }

        private void RemoveNodeCore(TreeNode node)
        {
            if (node._nativeItem != IntPtr.Zero && _owner != null && _owner.IsNativeHandleCreated)
            {
                if (_owner is TreeView treeView)
                {
                    NativeMethods.QTreeWidget_RemoveTopLevelItem(treeView.QtHandle, node._nativeItem);
                }
                else
                {
                    NativeMethods.QTreeWidgetItem_RemoveChild(((TreeNode)_owner)._nativeItem, node._nativeItem);
                }
                node._nativeItem = IntPtr.Zero;
            }
            node._parent = null;
        }

        object? IList.this[int index]
        {
            get => this[index];
            set
            {
                if (value is TreeNode node)
                {
                    this[index] = node;
                }
                else
                {
                    throw new ArgumentException("Value must be a TreeNode");
                }
            }
        }

        public int Count => _innerList.Count;
        public bool IsReadOnly => _innerList.IsReadOnly;
        public bool IsFixedSize => _innerList.IsFixedSize;
        public object SyncRoot => _innerList.SyncRoot;
        public bool IsSynchronized => _innerList.IsSynchronized;

        public void CopyTo(Array array, int index) => _innerList.CopyTo(array, index);
        public IEnumerator GetEnumerator() => _innerList.GetEnumerator();
    }
#pragma warning restore CS8767

}
