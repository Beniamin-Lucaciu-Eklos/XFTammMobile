using CoreGraphics;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Terranova.CrossPlatform.Mobile.Core.Views;
using Terranova.CrossPlatform.Mobile.iOS.Renderers;
using UIKit;
using Xamarin.Forms;
using Xamarin.Forms.Platform.iOS;
using Xamarin.Forms.PlatformConfiguration.iOSSpecific;

[assembly: ExportRenderer(typeof(ContentPage), typeof(TrnContentPageRenderer))]
namespace Terranova.CrossPlatform.Mobile.iOS.Renderers
{
    public class TrnContentPageRenderer : PageRenderer
    {
        private bool _loaded = false;

        private List<ToolbarItem> _secondaryItems;
        private UITableView _table;
        private UITapGestureRecognizer _tapGestureRecognizer;
        private UIView _transparentView;


        protected override void OnElementChanged(VisualElementChangedEventArgs e)
        {
            base.OnElementChanged(e);
            if (e.OldElement is not null || Element is null)
            {
                return;
            }

            if (!_loaded && Element is TrnContentPage page)
            {
                page.On<Xamarin.Forms.PlatformConfiguration.iOS>().SetUseSafeArea(true);
                page.Load();
                _loaded = true;
            }

            if (e.NewElement is ContentPage contentPage)
            {
                _secondaryItems = contentPage.ToolbarItems.Where(i => i.Order == ToolbarItemOrder.Secondary).ToList();
                _secondaryItems.ForEach(t => contentPage.ToolbarItems.Remove(t));
            }
        }

        public override void ViewWillAppear(bool animated)
        {
            base.ViewWillAppear(animated);
            if (Element is ContentPage element)
            {
                if (_secondaryItems is not null && _secondaryItems.Count > 0)
                {
                    if (element.ToolbarItems.Where(e => e.AutomationId == "moreButton").FirstOrDefault() is null)
                    {
                        element.ToolbarItems.Add(new ToolbarItem()
                        {
                            AutomationId = "moreButton",
                            Order = ToolbarItemOrder.Primary,
                            IconImageSource = "More",
                            Priority = 1,
                            Command = new Command(ToggleDropDownMenuVisibility)
                        });
                    }
                }
            }
        }

        private void ToggleDropDownMenuVisibility()
        {
            if (!IsTableExists())
            {
                if ((View?.Subviews is not null)
                    && (View.Subviews.Length > 0)
                    && (_secondaryItems is not null)
                    && (_secondaryItems.Count > 0))
                {
                    _table = OpenDropDownMenu(Element);
                    Add(_table);
                }
            }
            else
                CloseDropDownMenu();
        }

        private bool IsTableExists()
        {
            if (View?.Subviews is not null)
            {
                foreach (var subview in View.Subviews)
                {
                    if (_table is not null && subview == _table)
                    {
                        return true;
                    }
                }
            }
            if (_tapGestureRecognizer is not null)
            {
                _transparentView?.RemoveGestureRecognizer(_tapGestureRecognizer);
                _tapGestureRecognizer = null;
            }
            _table = null;
            _tapGestureRecognizer = null;
            return false;
        }

        private UITableView OpenDropDownMenu(Xamarin.Forms.VisualElement secondaryMenuSupport)
        {
            _transparentView = _transparentView = new UIView(new CGRect(0, 0, View.Bounds.Width, View.Bounds.Height))
            {
                BackgroundColor = UIColor.FromRGBA(0, 0, 0, 0)
            };
            _tapGestureRecognizer = new UITapGestureRecognizer(CloseDropDownMenu);
            _transparentView.AddGestureRecognizer(_tapGestureRecognizer);
            Add(_transparentView);

            UITableView table = null;
            if (_secondaryItems is not null && _secondaryItems.Count > 0)
            {
                table = new UITableView(GetPositionForDropDownMenu(56, 250))
                {
                    Source = new TableSource(_secondaryItems, _transparentView),
                    ClipsToBounds = false
                };

                table.ScrollEnabled = false;
                table.Layer.ShadowColor = Xamarin.Forms.Color.Black.ToCGColor();
                table.Layer.ShadowOpacity = 0.3f;
                table.Layer.ShadowRadius = 5.0f;
                table.Layer.ShadowOffset = new System.Drawing.SizeF(5.0f, 5.0f);
                table.BackgroundColor = Xamarin.Forms.Color.White.ToUIColor();
            }
            return table;
        }

        public override void ViewWillDisappear(bool animated)
        {
            CloseDropDownMenu();
            base.ViewWillDisappear(animated);
        }

        private RectangleF GetPositionForDropDownMenu(float rowHeight, float tableWidth)
        {
            if ((View?.Bounds is not null)
                && (_secondaryItems is not null)
                && (_secondaryItems.Count > 0))
            {
                return new RectangleF(
                    (float)View.Bounds.Width - tableWidth,
                    0,
                    tableWidth,
                    _secondaryItems.Count() * rowHeight);
            }
            else
            {
                return new RectangleF(0.0f, 0.0f, 0.0f, 0.0f);
            }
        }

        private void CloseDropDownMenu()
        {
            if (_table is not null)
            {
                if (_tapGestureRecognizer is not null)
                {
                    _transparentView?.RemoveGestureRecognizer(_tapGestureRecognizer);
                    _tapGestureRecognizer = null;
                }

                if (View?.Subviews is not null)
                {
                    foreach (var subview in View.Subviews)
                    {
                        if (subview == _table)
                        {
                            _table.RemoveFromSuperview();
                            break;
                        }
                    }

                    if (_transparentView is not null)
                    {
                        foreach (var subview in View.Subviews)
                        {
                            if (subview == _transparentView)
                            {
                                _transparentView.RemoveFromSuperview();
                                break;
                            }
                        }
                    }
                }
                _table = null;
                _transparentView = null;
            }
        }

        public override void ViewDidLayoutSubviews()
        {
            base.ViewDidLayoutSubviews();

            if (_table is not null)
            {
                if (Element is ContentPage)
                    PositionExistingDropDownMenu(56, 250);
            }
        }

        private void PositionExistingDropDownMenu(float rowHeight, float tableWidth)
        {
            if ((View?.Bounds is not null)
                && (_secondaryItems is not null)
                && (_secondaryItems.Count > 0)
                && (_table is not null))
            {
                _table.Frame = GetPositionForDropDownMenu(rowHeight, tableWidth);
            }
        }
    }
}

