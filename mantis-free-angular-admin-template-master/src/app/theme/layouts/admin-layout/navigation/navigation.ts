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
        title: 'Dashboard',
        type: 'item',
        classes: 'nav-item',
        url: '/',
        icon: 'dashboard',
        breadcrumbs: true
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
        icon: 'shop',

        target: false,
        breadcrumbs: true
      },
      {
        id: 'Sub Product',
        title: 'Sub Product',
        type: 'item',
        classes: 'nav-item',
        url: '/subproducts',
        icon: 'branches'
        ,
        target: false,
        breadcrumbs: true
      },
      {
        id: 'Product',
        title: 'Products',
        type: 'item',
        classes: 'nav-item',
        url: '/products',
        icon: 'shopping',
        target: false,
        breadcrumbs: true
      }
    ]
  },
      
   
 
  {
    id: 'Settings',
    title: 'Settings',
    type: 'group',
    icon: 'icon-navigation',
    children: [
      {
        id: 'options',
        title: 'Options',
        type: 'item',
        url: '/options',
        classes: 'nav-item',
        icon: 'setting',
        target: false,
        breadcrumbs: true
      }
    ]
  },
  {
    id: 'Orders',
    title: 'Orders',
    type: 'group',
    icon: 'icon-navigation',
    children: [
      {
        id: 'orders',
        title: 'Orders',
        type: 'item',
        url: '/orders',
        classes: 'nav-item',
        icon: 'ordered-list',
        target: false,
        breadcrumbs: true
      }
    ]
  }
];
