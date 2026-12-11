# QuickBuy Storefront

Angular 22 storefront for the QuickBuy demo. It loads the illustrative catalog from `GET {API_BASE_URL}/api/Produto`.

## Local development

Use Node.js 24.15 or newer:

```powershell
npm install
npm start
```

The local API URL is in `public/runtime-config.json` (`http://localhost:5149`). Start the API separately from `..\QuickBuy.Api`.

## Vercel

Set this folder as the project root and configure `API_BASE_URL` as the HTTPS base URL for the deployed API, without a trailing slash or `/api`. The build script validates this setting and writes it into `runtime-config.json` before the production build.

Products and prices are illustrative. The shopping bag is local to the browser and checkout is disabled.

## Photography credits

Product and collage photos are local copies of images from Unsplash:

- `sneaker-01.jpg` — Antoine Pouligny, [Unsplash](https://unsplash.com/photos/a-checkered-shoe-hangs-from-a-string-outdoors-k4x-ul4yR28)
- `sneaker-02.jpg` — Dima Solomin, [Unsplash](https://unsplash.com/photos/a-pair-of-black-and-white-shoes-PPCxeroNsPA)
- `bmx-01.jpg` — Yomex Owo, [Unsplash](https://unsplash.com/photos/man-riding-on-BMX-bike-under-clear-blue-sky-qNJ_C49uMH0)
- `bmx-02.jpg` — Maxim Titov, [Unsplash](https://unsplash.com/photos/a-man-riding-a-bike-on-a-ramp-SCIJS2ndJQg)
- `phone-01.jpg` — Rahul Chakraborty, [Unsplash](https://unsplash.com/photos/smartphone-and-laptop-workspace-xsGxhtAsfSA)
- `phone-02.jpg` — Rodion Kutsaiev, [Unsplash](https://unsplash.com/photos/person-holding-smartphone-0VGG7cqTwCo)
- `accessory-01.jpg` — C D-X, [Unsplash](https://unsplash.com/photos/flatlay-photography-of-wireless-headphones-PDX_a_82obo)
- `accessory-02.jpg` — Karl Köhler, [Unsplash](https://unsplash.com/photos/black-mizu-stainless-steel-tumbler-dGIEMeN2MV8)
