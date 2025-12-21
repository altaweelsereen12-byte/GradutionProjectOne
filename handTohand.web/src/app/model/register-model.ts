export class UserRegisterModel {
  username: string;
  firstName: string;
  lastName: string;
  email: string;
  mobileNumber: string;
  address: string;
  password: string;
  confirmPassword: string;


}
export class UserLoginModel {
  username: string; 
  password: string;


}
export class changepasswordModel {

  email: string;
  newPassword: string;
  confirmPassword: string;
  code: string;
}

export class UserToken {
  sub: string;          // admin Id
  unique_name: string;  // full name
  role: string;         // role
  exp?: number;         // optional: expiry
  given_name: string//role
  name:string
}

export class topProduct {


  productId: number;
  productName: string;
  productVariant: productVariantModel; 
  totalOrdered: number;
}
export class productVariantModel {
  id: number;
  product: ProductModel;
  price: number;
  variantOptions: VariantOptionsModel[]=[]
}
export class VariantOptionsModel {
  optionValue: OptionValueModel
  id: number;

}
export class ProductModel {
  id: number;
  subProduct: SubProductModel;
  description: string;
  basePrice: number;
  productImages: ProductImagesModel[]
}
export class ProductImagesModel {
  id: number
  imageUrl: string;

}
export class SubProductModel {
  id: number;
  name: string;
  mainProduct:MainProductModel
}
export class MainProductModel {
  id: number;
  name: string;
}
export class OptionValueModel {
  id: number;
  option: OptionModel
  value:string
}
export class OptionModel {
  id: number;
  name: string;
}
export class PriceOption {
  floor: number;
  ceil: number;
  step: number;
  translate: any
}
