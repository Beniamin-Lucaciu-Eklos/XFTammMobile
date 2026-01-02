using System;
using System.Collections.Generic;
using System.Linq;

namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    internal class DtoDescriptorTreeBuilder
    {
        private readonly TrnPropertyInfo _property;
        private readonly DtoDescriptor _rootDescriptor;
        private readonly List<Tuple<DtoDescriptor, DtoDescriptor>> _addedDescriptors;
        private readonly List<Tuple<DtoDescriptor, DtoDescriptor>> _removedDescriptors;

        /// <summary>
        /// DtoDescriptorTreeBuilder
        /// </summary>
        /// <param name="property">TrnPropertyInfo property</param>
        /// <param name="rootDescriptor">DtoDescriptor rootDescriptor</param>
        public DtoDescriptorTreeBuilder(TrnPropertyInfo property, DtoDescriptor rootDescriptor)
        {
            _property = property;
            _rootDescriptor = rootDescriptor;
            _addedDescriptors = new List<Tuple<DtoDescriptor, DtoDescriptor>>();
            _removedDescriptors = new List<Tuple<DtoDescriptor, DtoDescriptor>>();
        }

        /// <summary>
        /// DoIt
        /// </summary>
        public void DoIt()
        {
            Invalidate();

            var dtoNames = _property.PathNameElements.Take(_property.PathNameElements.Count() - 1);
            int count = dtoNames.Count();

            if (count == 0)
            {
                return;
            }

            DtoDescriptor currentDescriptor = _rootDescriptor;

            for (int i = 0; i < count; i++)
            {
                var dtoName = dtoNames.ElementAt(i);
                var childDescriptor = currentDescriptor.FindChild(dtoName);

                if (childDescriptor is null)
                {
                    childDescriptor = currentDescriptor.AddChildIfMatch(dtoName);
                    if (childDescriptor is null)
                    {
                        Invalidate();
                        break;
                    }

                    _addedDescriptors.Add(new Tuple<DtoDescriptor, DtoDescriptor>(currentDescriptor, childDescriptor));
                }

                currentDescriptor = childDescriptor;
                IsValid = true;
            }

            if (IsValid)
            {
                LeafDescriptor = currentDescriptor;
            }
        }

        /// <summary>
        /// Undo
        /// </summary>
        public void Undo()
        {
            foreach (var addedDescriptor in _addedDescriptors)
                addedDescriptor.Item1.Children.Remove(addedDescriptor.Item2);

            _addedDescriptors.Clear();

            foreach (var removedDescriptor in _removedDescriptors)
                removedDescriptor.Item1.Children.Add(removedDescriptor.Item2);

            _removedDescriptors.Clear();
        }

        private void Invalidate()
        {
            Undo();
            LeafDescriptor = null;
            IsValid = false;
        }

        /// <summary>
        /// IsValid
        /// </summary>
        public bool IsValid { get; private set; }

        /// <summary>
        /// LeafDescriptor
        /// </summary>
        public DtoDescriptor LeafDescriptor { get; private set; }
    }
}