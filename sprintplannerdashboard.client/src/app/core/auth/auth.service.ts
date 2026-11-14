import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Service } from '@angular/core';
import { LoginFormModel } from '../../features/user/login/models/login-form-model';
import { LOCAL_STORAGE_TOKEN_KEY } from '../../shared/paths';
import { RegisterFormModel } from '../../features/user/register/models/register-form-model';
import { Observable, tap } from 'rxjs';
import { TokenModel } from '../../features/user/login/models/token-model';

@Service()
export class AuthService {
    http = inject(HttpClient);
    baseUrl = '/api';

    private readonly REFRESH_TOKEN_KEY = 'refreshToken';
    private readonly EXPIRY_TOKEN_KEY = 'refreshTokenExpiryTime';

    registerUser(formData:RegisterFormModel)
    {
        console.log('registerUser function reached.');
        return this.http.post(this.baseUrl + '/register', formData);
    }

    loginUser(formData:LoginFormModel)
    {
        console.log('loginUser function reached.');
        return this.http.post<TokenModel>(this.baseUrl + '/login', formData)
        .pipe(tap(tokens => this.storeTokens(tokens)));
    }

     //checks if the user has a token in the local storage, 
    // if true then the user is logged in.
    isLoggedIn()
    {
        return localStorage.getItem(LOCAL_STORAGE_TOKEN_KEY) != null ? true:false;
    }

    getTokens()
    {
        return {
            accessToken: localStorage.getItem(LOCAL_STORAGE_TOKEN_KEY),
            refreshToken: localStorage.getItem(this.REFRESH_TOKEN_KEY),
            refreshTokenExpiryTime: localStorage.getItem(this.EXPIRY_TOKEN_KEY),
        };
    }

    deleteTokens()
    {
        localStorage.removeItem(LOCAL_STORAGE_TOKEN_KEY);
        localStorage.removeItem(this.REFRESH_TOKEN_KEY);
        localStorage.removeItem(this.EXPIRY_TOKEN_KEY);
    }

    storeTokens(tokens: TokenModel) {
        localStorage.setItem(LOCAL_STORAGE_TOKEN_KEY, tokens.accessToken);
        localStorage.setItem(this.REFRESH_TOKEN_KEY, tokens.refreshToken);
        localStorage.setItem(this.EXPIRY_TOKEN_KEY, tokens.refreshTokenExpiryTime);
    }

    getClaims()
    {
        return JSON.parse(window.atob(this.getTokens().accessToken!.split('.')[1]));
    }

    refresh():Observable<any>
    {
        return this.http.post<any>("", this.getTokens().accessToken);
    }

}
