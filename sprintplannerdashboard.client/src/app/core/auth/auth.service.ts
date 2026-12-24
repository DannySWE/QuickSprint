import { HttpClient, httpResource } from '@angular/common/http';
import { inject, Service, signal } from '@angular/core';
import { LoginFormModel } from '../../features/user/login/models/login-form-model';
import { LOCAL_STORAGE_TOKEN_KEY } from '../../shared/paths';
import { RegisterFormModel } from '../../features/user/register/models/register-form-model';
import { Observable, tap } from 'rxjs';
import { TokenModel } from '../../features/user/login/models/token-model';

@Service()
export class AuthService {
    http = inject(HttpClient);
    baseUrl = '/api';
    loggedInToken = signal<string | null>('');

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
        // this.loggedInToken.set(localStorage.getItem(LOCAL_STORAGE_TOKEN_KEY));
        // return localStorage.getItem(LOCAL_STORAGE_TOKEN_KEY) != null ? true:false;
        const token = localStorage.getItem(LOCAL_STORAGE_TOKEN_KEY);

        if (!token || this.isTokenExpired(token)) {
            this.deleteTokens();
            return false;
        }

        this.loggedInToken.set(token);
        return true;
}

private isTokenExpired(token: string): boolean {
  try {
    const payloadBase64 = token.split('.')[1].replace(/-/g, '+').replace(/_/g, '/');
    const payload = JSON.parse(atob(payloadBase64));

    if (!payload.exp) {
      return false;
    }

    // JWT 'exp' is in seconds; Date.now() is in milliseconds
    return payload.exp * 1000 <= Date.now();
  } catch {
    return true;
  }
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
        this.loggedInToken.set(null);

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
