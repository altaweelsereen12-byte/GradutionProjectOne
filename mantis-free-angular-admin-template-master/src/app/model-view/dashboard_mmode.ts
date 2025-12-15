export class OrdersSummary {
  totalOrdersToday: number;
  pending: number;
  shipped: number;
  delivered: number;
  cancelled: number;
}

export class ProductsSummary {
  productsToday: number;
  topProducts: { productName: string; totalOrderedQuantity: number; }[];
}

export class UsersSummary {
  usersToday: number;
  adminsCount: number;
}

export class Dashboard {
  ordersSummary: OrdersSummary;
  productsSummary: ProductsSummary;
  usersSummary: UsersSummary;
}
