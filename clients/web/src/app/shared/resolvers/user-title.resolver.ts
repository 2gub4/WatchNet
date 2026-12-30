import { ResolveFn } from "@angular/router";
import { environment } from "@env/environment";

const base = environment.appBaseTitle;

export function userTitleResolver(concretePage: string = ''): ResolveFn<string> {
  let subpage;
  switch (concretePage) {
    case 'lists':
      subpage = ' - Listy';
      break;
    case 'ratings':
      subpage = ' - Oceny';
      break;
    default:
      subpage = concretePage ? ` - ${concretePage}` : '';
  }
  return (route) => {
    const username = route.paramMap.get('username');
    const title = username ? 
      `${base} | ${username}` : 
      `${base} | Profil użytkownika`;

    return `${title}${subpage}`;
  }
};