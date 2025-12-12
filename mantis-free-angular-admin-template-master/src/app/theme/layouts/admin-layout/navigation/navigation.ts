export interface NavigationItem {
  id: string;
  title: string;
  type: 'item' | 'collapse' | 'group';
  translate?: string;
  icon?: string;
  hidden?: boolean;
  url?: string;
  classes?: string;
  groupClasses?: string;
  exactMatch?: boolean;
  external?: boolean;
  target?: boolean;
  breadcrumbs?: boolean;
  children?: NavigationItem[];
  link?: string;
  description?: string;
  path?: string;
}

export const NavigationItems: NavigationItem[] = [
  {
    id: 'dashboard',
    title: 'Dashboard',
    type: 'group',
    icon: 'icon-navigation',
    children: [
      {
        id: 'default',
        title: 'Default',
        type: 'item',
        classes: 'nav-item',
        url: '/dashboard/default',
        icon: 'dashboard',
        breadcrumbs: false
      }
    ]
  },
  {
    id: 'Product details',
    title: 'Product details',
    type: 'group',
    icon: 'shopping-cart',
    children: [
      {
        id: 'Main Product',
        title: 'Main Product',
        type: 'item',
        classes: 'nav-item',
        url: '/mainproducts',
        icon: 'package',

        target: false,
        breadcrumbs: true
      },
      {
        id: 'Sub Product',
        title: 'Sub Product',
        type: 'item',
        classes: 'nav-item',
        url: '/Sub-Product',
        icon: 'layers'
        ,
        target: false,
        breadcrumbs: false
      },
      {
        id: 'Product',
        title: 'Products',
        type: 'item',
        classes: 'nav-item',
        url: '/products',
        icon: 'up',
        target: false,
        breadcrumbs: false
      }
    ]
  },
      
   
 
  {
    id: 'other',
    title: 'Other',
    type: 'group',
    icon: 'icon-navigation',
    children: [
      {
        id: 'sample-page',
        title: 'Sample Page',
        type: 'item',
        url: '/sample-page',
        classes: 'nav-item',
        icon: 'chrome'
      }
    ]
  }
];
