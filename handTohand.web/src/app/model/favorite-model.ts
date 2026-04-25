// models/favorite.model.ts
export interface FavoriteProductDto {
  productId: number;
  name: string;
  basePrice: number;
  createdAt: string;
  images: { imageUrl: string }[];
  subProductResult?: {
    name: string;
    mainProduct?: { name: string };
  };
}

export interface ToggleFavoriteDto {
  productId: number;
}

export interface FavoriteResultDto {
  isFavorite: boolean;
  message: string;
}
