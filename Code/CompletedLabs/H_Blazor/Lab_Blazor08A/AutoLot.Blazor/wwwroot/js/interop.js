var skimedicInterop = {};
skimedicInterop.setLocalStorage = function(key, data) {
    localStorage.setItem(key, data); //scoped to browser window
}
skimedicInterop.getLocalStorage = function(key) {
    return localStorage.getItem(key);
}
skimedicInterop.setSessionStorage = function(key, data) {
    sessionStorage.setItem(key, data); //scoped to browser tab
}
skimedicInterop.getSessionStorage = function(key) {
    return sessionStorage.getItem(key);
}
