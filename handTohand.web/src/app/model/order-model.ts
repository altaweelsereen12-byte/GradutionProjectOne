import { OptionValueModel } from "./register-model";

export class OrderModel {
  id: number;
  orderNumber: string;
  userName: string;
  fullName: string;
  totalAmount: number;
  status: number;
  createdAt: string;
  orderItems?: OrderItemModel[];
  cancelledAt: Date;
  cancelledBy: string;
  cancelReason: string;
}

export class OrderItemModel {
  productName: string;
  quantity: number;
  unitPrice: number;
  subTotal: number;
  productVariant: ProductVariantModel
}
export class ProductVariantModel {
  id: number;
  variantOptions: VariantOptionModel[] = [];

}
export class VariantOptionModel {
  id: number;
  variantId: number;
  optionValue: OptionValueModel
}
export class PagedOrdersModel {
  orders: OrderModel[] = [];
  totalCount: number;
  page: number;
  pageSize: number;
}
