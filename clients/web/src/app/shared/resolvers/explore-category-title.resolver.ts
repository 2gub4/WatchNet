import { ResolveFn } from "@angular/router";
import { environment } from "@env/environment";

const base = environment.appBaseTitle;

export const exploreCategoryTitleResolver: ResolveFn<string> = (route) => {
  const category = route.paramMap.get('category');
  return category ? `${base} | Odkrywaj: ${category}` : `${base} | Odkrywaj`;
};