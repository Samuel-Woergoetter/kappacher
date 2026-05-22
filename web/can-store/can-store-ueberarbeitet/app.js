const BASE_URL = 'https://mdn.github.io/learning-area/javascript/apis/fetching-data/can-store'

const searchInput = document.getElementById("search");
const form = document.getElementById("guess-form");

const vegetables = document.getElementById("vegetables");
const meat = document.getElementById("meat");
const soup = document.getElementById("soup");

const productsElement = document.getElementById('products')

const cartcanvas = document.getElementById("cart-canvas");
const cartitems = document.getElementById("cart-items");

const checkoutvalue = document.getElementById("checkoutvalue");

const cartlist = JSON.parse(localStorage.getItem('products') || '[]');

const fetchProducts = async () => {
    const response = await fetch(BASE_URL + '/products.json');
    return await response.json();
}

const printProduct = (product) => {
    productsElement.innerHTML +=
        `<div class="card" style="width: 20rem; padding: 3px; margin: 3px; background-color: #d1e7dd;">
            <img src="${BASE_URL + "/images/" + product.image}" class="card-img-top" alt="...">
            <div class="card-body">
                <div class="row align-items-center" style="margin-bottom: 10px">
                    <div class="col"><h4 class="card-text">${product.name}</h4>
                 </div>
                <div class="col">
                    <button onclick="addToCart('${product.name}')" type="button" class="btn btn-outline-success add-cart">Add to Cart</button>
                </div>
            </div>
            <button type="button" class="btn btn-success">Price: ${product.price.toFixed(2)}€ | Type: ${product.type}</button>
        </div>`;
}

const LoadProducts = async (event) => {
    event.preventDefault()
    const products = await fetchProducts();
    const search = [searchInput.value, vegetables.checked, meat.checked, soup.checked];

    productsElement.innerHTML = ''

    products.forEach(product => {
        if (product.name.toLowerCase().includes(search[0].toLowerCase())){
            if (search[1] === true && product.type === "vegetables"){
                printProduct(product);
            }
            else if (search[2] === true && product.type === "meat"){
                printProduct(product);
            }
            else if (search[3] === true && product.type === "soup"){
                printProduct(product);
            }
            else if (search[1] === false && search[2] === false && search[3] === false){
                printProduct(product);
            }
        }
    });
}

const addToCart = async (productName) => {
        const products = await fetchProducts();
        let price  = 0;
        const existingItem = cartlist.find(cartinlist => cartinlist.name === productName);

        if (existingItem) {
            existingItem.quantity += 1;
        } else {
            products.forEach(product => {
                if(product.name === productName){
                    price = product.price
                }
            });
            cartlist.push({ name: productName, price: price, quantity: 1});
        }
        localStorage.setItem('products', JSON.stringify(cartlist)) || '[]'
}

const displayCart = async () => {
    const products = await fetchProducts();
    cartitems.innerHTML = '';

    cartlist.forEach((cartinlist) => {
        const items = document.createElement("div");
        products.forEach(product => {
            if(product.name === cartinlist.name){
                items.innerHTML = `<button onClick="removefromCart('${product.name}')" type="button" class="btn btn-outline-danger remove-cart" style="margin: 5px;">
                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-x-circle" viewBox="0 0 16 16">
                        <path d="M8 15A7 7 0 1 1 8 1a7 7 0 0 1 0 14m0 1A8 8 0 1 0 8 0a8 8 0 0 0 0 16"/>
                        <path d="M4.646 4.646a.5.5 0 0 1 .708 0L8 7.293l2.646-2.647a.5.5 0 0 1 .708.708L8.707 8l2.647 2.646a.5.5 0 0 1-.708.708L8 8.707l-2.646 2.647a.5.5 0 0 1-.708-.708L7.293 8 4.646 5.354a.5.5 0 0 1 0-.708"/>
                    </svg>
                <i class="bi bi-x-circle"></i>
                </button> ${cartinlist.quantity}x | ${cartinlist.name} | Price: ${(product.price * cartinlist.quantity).toFixed(2)}€`;
                cartitems.appendChild(items);
            }
        });
    });

    let value = 0;
    cartlist.forEach((cartinlist) => {
        value += cartinlist.price * cartinlist.quantity;
    });
    checkoutvalue.innerHTML = `Total: ${value.toFixed(2)}€ <a href="/can-store/checkout?amount=${value.toFixed(2)}"><button type="button" class="btn btn-info" style="margin: 5px;">Check Out</button></a>`;
}

const removefromCart = (productName) => {
    for (let i = 0; i < cartlist.length; i++) {
        
        if (cartlist[i].name === productName && cartlist[i].quantity > 1) {
            cartlist[i].quantity -= 1;
        }
        else if (cartlist[i].name === productName) {
            cartlist.splice(i, 1);
        }
    }
    localStorage.setItem('products', JSON.stringify(cartlist)) || '[]'
    displayCart();
}

window.addEventListener('DOMContentLoaded', LoadProducts);

form.addEventListener("submit", LoadProducts);

cartcanvas.addEventListener("click", displayCart);