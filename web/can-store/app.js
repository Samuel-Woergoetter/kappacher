const BASE_URL = 'https://mdn.github.io/learning-area/javascript/apis/fetching-data/can-store'

const filters = document.getElementsByClassName("filter");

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
    const productdiv = document.createElement('div');
    productdiv.innerHTML =
        `<div class="card" style="width: 20rem; padding: 3px; margin: 3px; background-color: #d1e7dd;">
            <img src="${BASE_URL + "/images/" + product.image}" class="card-img-top" alt="...">
            <div class="card-body">
                <div class="row align-items-center" style="margin-bottom: 10px">
                    <div class="col"><h4 class="card-text">${product.name}</h4>
                 </div>
                <div class="col">
                    <button value="${product.name}" type="button" class="btn btn-outline-success add-cart">Add to Cart</button>
                </div>
            </div>
            <button type="button" class="btn btn-outline-success">Price: ${product.price.toFixed(2)}€ | Type: ${product.type}</button>
        </div>`;
    productsElement.appendChild(productdiv);
}

const handleSubmit = async (event) => {
    event.preventDefault();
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
            else if (search[1] === false  && search[2] === false && search[3] === false){
                printProduct(product);
            }
        }
    });
}

const addToCart = async (event) => {
    event.preventDefault();

    const clickedButton = event.target.closest(".add-cart");
    if (clickedButton) {
        const products = await fetchProducts();

        const item = clickedButton.value;
        let price  = 0;
        const existingItem = cartlist.find(cartinlist => cartinlist.name === item);

        if (existingItem) {
            existingItem.quantity += 1;
        } else {
            products.forEach(product => {
                if(product.name === item){
                    price = product.price
                }
            });
            cartlist.push({ name: item, price: price,quantity: 1});
        }
        localStorage.setItem('products', JSON.stringify(cartlist)) || '[]'
    }
}

const displayCart = async (event) => {
    event.preventDefault();
    const products = await fetchProducts();
    cartitems.innerHTML = '';

    cartlist.forEach((cartinlist, index) => {
        const items = document.createElement("div");
        products.forEach(product => {
            if(product.name === cartinlist.name){
                items.innerHTML = `<div><button value="${index}" type="button" class="btn btn-outline-danger remove-cart" style="margin: 5px;">
                    <svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" fill="currentColor" class="bi bi-x-circle" viewBox="0 0 16 16">
                        <path d="M8 15A7 7 0 1 1 8 1a7 7 0 0 1 0 14m0 1A8 8 0 1 0 8 0a8 8 0 0 0 0 16"/>
                        <path d="M4.646 4.646a.5.5 0 0 1 .708 0L8 7.293l2.646-2.647a.5.5 0 0 1 .708.708L8.707 8l2.647 2.646a.5.5 0 0 1-.708.708L8 8.707l-2.646 2.647a.5.5 0 0 1-.708-.708L7.293 8 4.646 5.354a.5.5 0 0 1 0-.708"/>
                    </svg>
                </button> ${cartinlist.quantity}x | ${cartinlist.name} | Price: ${(product.price * cartinlist.quantity).toFixed(2)}€</div>`;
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

const removefromCart = (event) => {
    event.preventDefault();
    const clickedButton = event.target.closest(".remove-cart");
    if (!clickedButton) {
        return;
    }

    const index = Number(clickedButton.value);

    if (cartlist[index].quantity > 1) {
        cartlist[index].quantity -= 1;
    }
    else{
        cartlist.splice(index, 1);
    }

    localStorage.setItem('products', JSON.stringify(cartlist)) || '[]'
    displayCart(event);
}

window.addEventListener('DOMContentLoaded', handleSubmit);

form.addEventListener("submit", handleSubmit);

Array.from(filters).forEach((filter) => {
    filter.addEventListener("change", handleSubmit);
});

productsElement.addEventListener("click", addToCart);

cartcanvas.addEventListener("click", (event) => {
    displayCart(event);
});

cartitems.addEventListener("click", (event) => {
    if (event.target.closest(".remove-cart")) {
        removefromCart(event);
    }
});
