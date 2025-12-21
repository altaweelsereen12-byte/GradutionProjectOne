import { VariantOptionsModel } from "../model/register-model";


export class MainProductsModel {
  id: number;
  name: string;
  description: string;
  createdDate: Date;
  createdBy: number;
  isDeleted: boolean;
}
export class MainProductsFilterModel {

  name: string;

}

export class SearchFilterModel {
  query: string
  minPrice: number = 0;
  maxPrice: number;
  optionValueIds: number[]=[]
  sortBy: string;
  page: number;
  pageSize: number;
  subProduct: number;
  admainId: number;

}
export class OptionsModel {
  id: number;
  name: string
  values: OptionValuesModel[] = []
}
export class SubProductsModel {
  id: number;
  name: string
  description: string
  mainProductId: number;
  mainProduct: MainProductsModel;
}
export class OptionValuesModel {

  id: number;
  value: string
  optionId: number
}
export class SearchProductResultDto<T> {
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  items: T[];
}
export class ProductResultItemDto {
  id: number;
  name: string;
  description: string;
  basePrice: number;
  variants: VariantDto[];
  optionValueIds: number[];
  images: ImageBase64Dto[] = []
  subProduct: SubProductsModel
  subProductResult: SubProductsModel
  currentSlide: any
}
export class ImageBase64Dto {
  id: number;
  imageUrl: string;
  file: File;
}
export class VariantDto {
  id?: number;
  sku?: string;
  price: number;
  quantity: number;
  barcode?: string;
  imageUrl?: string;
  optionValueIds: number[];
  variantOptions: VariantOptionsModel[]=[]
}

export class ProductCreateDto {
  id?: number;
  name?: string;
  description?: string;
  basePrice?: number;
  optionValueIds: number[] = []; // القيم المتاحة لهذا المنتج
  variants: VariantDto[] = [];
  images: ImageBase64Dto[] = []; // صور المنتج
  subProduct: number

}
