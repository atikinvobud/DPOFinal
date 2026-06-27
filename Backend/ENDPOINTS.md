# API Endpoints

> Общий формат ответа (по `Result<T>` и `ErrorService.ToHttpResult()`):
> - Успех (`OkObjectResult(result)`):
>   
```json
>   { "isSuccess": true, "value": <T> }
>   
```
> - Ошибка (`ObjectResult(result)` + StatusCode из ErrorCode):
>   
```json
>   { "isSuccess": false, "value": null, "errorMessage": "string", "code": "ErrorCode" }
>   ```

## 1) Authorization (Auth) — Base: `auth`

### 1.1 `POST /auth/registr`
1. **Что делает:** регистрация пользователя
2. **Метод и URL:** `POST /auth/registr`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса (RegistrDTO):**
   
```json
   {
     "role": "string",
     "email": "string",
     "password": "string",
     "repeatPassword": "string",
     "fullName": "string",
     "phoneNumber": "string?",
     "specializationId": "guid?"
   }
   
```
6. **Пример ответа (успех, value = Guid?):**
   
```json
   {
     "isSuccess": true,
     "value": "d2719c2c-2b3c-4a6a-9f8e-9d6f0e5b3b21"
   }
   
```
   или `value: null`
7. **Сущности:** userId (Guid?).

---

### 1.2 `POST /auth/login`
1. **Что делает:** вход пользователя
2. **Метод и URL:** `POST /auth/login`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса (LoginDTO):**
   
```json
   {
     "login": "string",
     "password": "string"
   }
   
```
6. **Пример ответа (успех, value = AnswerLoginDTO):**
   
```json
   {
     "isSuccess": true,
     "value": {
       "userId": "d2719c2c-2b3c-4a6a-9f8e-9d6f0e5b3b21",
       "token": "string",
       "cookieName": "string",
       "expireMinutes": 30
     }
   }
   
```
7. **Сущности (AnswerLoginDTO):** userId, token, cookieName, expireMinutes.

---

### 1.3 `POST /auth/logout`
1. **Что делает:** выход пользователя
2. **Метод и URL:** `POST /auth/logout`
3. **Нужна ли авторизация:** Да — JWT (UserId берется из JWT)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа (успех, value = bool):**
   
```json
   {
     "isSuccess": true,
     "value": true
   }
   
```
7. **Сущности:** результат logout (bool).

---

### 1.4 `POST /auth/refresh`
1. **Что делает:** обновление токена
2. **Метод и URL:** `POST /auth/refresh`
3. **Нужна ли авторизация:** Да — JWT (UserId берется из JWT)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа (успех, value = ChangeTokenDTO):**
   
```json
   {
     "isSuccess": true,
     "value": {
       "accessToken": "string"
     }
   }
   
```
7. **Сущности (ChangeTokenDTO):** accessToken.

---

## 2) Doctor Schedule — Base: `doctor/schedule`

### 2.1 `POST /doctor/schedule`
1. **Что делает:** создание расписания врача
2. **Метод и URL:** `POST /doctor/schedule`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса (CreateDoctorScheduleDTO):**
   
```json
   {
     "doctorId": "guid",
     "dayOfWeek": 0,
     "startTime": "HH:mm:ss",
     "endTime": "HH:mm:ss",
     "address": "string"
   }
   
```
6. **Пример ответа (успех, value = bool):**
   
```json
   { "isSuccess": true, "value": true }
   ```

---

### 2.2 `DELETE /doctor/schedule/{id}`
1. **Что делает:** удаление расписания врача
2. **Метод и URL:** `DELETE /doctor/schedule/{id}`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса (DeleteDoctorScheduleDTO):**
   
```json
   { "doctorId": "guid" }
   
```
6. **Параметры маршрута:**
   - `id` (Guid)
7. **Пример ответа (успех, value = bool):**
   
```json
   { "isSuccess": true, "value": true }
   ```

---

### 2.3 `GET /doctor/schedule`
1. **Что делает:** получение расписаний текущего врача
2. **Метод и URL:** `GET /doctor/schedule`
3. **Нужна ли авторизация:** Да — JWT (UserId из JWT)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа (успех, value = CreateDoctorScheduleDTO[]):**
   
```json
   {
     "isSuccess": true,
     "value": [
       {
         "doctorId": "guid",
         "dayOfWeek": 0,
         "startTime": "HH:mm:ss",
         "endTime": "HH:mm:ss",
         "address": "string"
       }
     ]
   }
   ```

---

### 2.4 `PUT /doctor/schedule/update`
1. **Что делает:** обновление расписания
2. **Метод и URL:** `PUT /doctor/schedule/update`
3. **Нужна ли авторизация:** Да — JWT
4. **Параметры запроса:** отсутствуют
5. **Тело запроса (PutDoctorScheduleDTO):**
   
```json
   {
     "id": "guid",
     "doctorId": "guid?",
     "dayOfWeek": 0,
     "startTime": "HH:mm:ss?",
     "endTime": "HH:mm:ss?",
     "address": "string?"
   }
   
```
6. **Пример ответа (успех, value = bool):**
   
```json
   { "isSuccess": true, "value": true }
   ```

---

## 3) Medicine — Base: `medicine`

### 3.1 `GET /medicine`
1. **Что делает:** получение всех лекарств
2. **Метод и URL:** `GET /medicine`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа (успех, value = GetMedidicneDTO[]):**
   
```json
   {
     "isSuccess": true,
     "value": [
       {
         "id": "guid",
         "name": "string",
         "dosage": 0,
         "rulesOfTaking": "string"
       }
     ]
   }
   ```

---

### 3.2 `POST /medicine/create`
1. **Что делает:** создание лекарства
2. **Метод и URL:** `POST /medicine/create`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** `PostMedicineDTO`
6. **Пример ответа (успех, value = Guid):**
   
```json
   { "isSuccess": true, "value": "guid" }
   ```

---

### 3.3 `PUT /medicine/Update`
1. **Что делает:** обновление лекарства
2. **Метод и URL:** `PUT /medicine/Update`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** `PutMedicineDTO`
6. **Пример ответа:**
   
```json
   { "isSuccess": true, "value": true }
   ```

---

### 3.4 `DELETE /medicine/Delete`
1. **Что делает:** удаление лекарства
2. **Метод и URL:** `DELETE /medicine/Delete`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** `DeleteMedicineDTO`
6. **Пример ответа:**
   
```json
   { "isSuccess": true, "value": true }
   ```

---

## 4) Specialization — Base: `specialization`

### 4.1 `GET /specialization`
1. **Что делает:** получение всех специализаций
2. **Метод и URL:** `GET /specialization`
3. **Нужна ли авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа (успех, value = GetSpecializationDTO[]):**
   
```json
   {
     "isSuccess": true,
     "value": [
       { "id": "guid", "name": "string", "slotTime": 0 }
     ]
   }
   ```

---

### 4.2 `POST /specialization/create`
1. **Метод и URL:** `POST /specialization/create`
2. **Авторизация:** Нет
3. **Тело запроса:** `PostSpecaializationDTO` (name, slotTime)
4. **Пример ответа (успех, value = Guid):**
   
```json
   { "isSuccess": true, "value": "guid" }
   ```

---

### 4.3 `PUT /specialization/Update`
1. **Метод и URL:** `PUT /specialization/Update`
2. **Авторизация:** Нет
3. **Тело запроса:** `PutSpecializationDTO`
4. **Пример ответа:**
   
```json
   { "isSuccess": true, "value": true }
   ```

---

### 4.4 `DELETE /specialization/Delete`
1. **Метод и URL:** `DELETE /specialization/Delete`
2. **Авторизация:** Нет
3. **Тело запроса:** `DeleteSpecializationDTO` (Id)
4. **Пример ответа:**
   
```json
   { "isSuccess": true, "value": true }
   ```

---

## 5) Status — Base: `status`

### 5.1 `GET /status`
1. **Метод и URL:** `GET /status`
2. **Авторизация:** Нет
3. **Пример ответа (value = GetStatusDTO[]):**
   
```json
   {
     "isSuccess": true,
     "value": [
       { "id": "guid", "name": "Booked", "slotTime": 0 }
     ]
   }
   ```

---

### 5.2 `POST /status/create`
- value = Guid
```json
{ "isSuccess": true, "value": "guid" }
```

---

### 5.3 `PUT /status/Update`
- value = bool
```json
{ "isSuccess": true, "value": true }
```

---

### 5.4 `DELETE /status/Delete`
- value = bool
```json
{ "isSuccess": true, "value": true }
```

---

## 6) Slots — Base: `slots`

### 6.1 `POST /slots/generate`
- авторизация: JWT
- value = bool
```json
{ "isSuccess": true, "value": true }
```

---

### 6.2 `POST /slots/book`
- по коду: JWT (UserId из JWT)
- value = bool
```json
{ "isSuccess": true, "value": true }
```

---

### 6.3 `POST /slots/medicine`
- value = bool
```json
{ "isSuccess": true, "value": true }
```

---

### 6.4 `PATCH /slots/status`
- value = bool
```json
{ "isSuccess": true, "value": true }
```

---

### 6.5 `GET /slots`
- value = SlotResponseDTO[]
```json
{
  "isSuccess": true,
  "value": [
    {
      "id": "guid",
      "timeOfStart": "2026-06-20T10:00:00",
      "doctorId": "guid",
      "doctorName": "string",
      "specialization": "string",
      "status": "Booked"
    }
  ]
}
```

---

### 6.6 `GET /slots/mySlots`
- авторизация: JWT
- value = SlotResponseDTO[]
(структура такая же, как у `GET /slots`)

---

### 6.7 `DELETE /slots/delete`
- авторизация: JWT
- value = bool
```json
{ "isSuccess": true, "value": true }
```

---

### 6.8 `GET /slots/doctorsSlots`
- авторизация: JWT
- value = GetExtendedSlot[]
```json
{
  "isSuccess": true,
  "value": [
    {
      "id": "guid",
      "timeOfStart": "2026-06-20T10:00:00",
      "doctorId": "guid",
      "doctorName": "string",
      "patientId": "guid",
      "patientName": "string",
      "phoneNumber": "string",
      "specializationId": "guid",
      "specialization": "string",
      "statusdId": "guid",
      "status": "Booked",
      "overAll": "string"
    }
  ]
}
```

---

### 6.9 `PATCH /slots/conclusion`
- авторизация: JWT
- value = bool
```json
{ "isSuccess": true, "value": true }
```

---

## 7) User — Base: `user`

### 7.1 `GET /user/GetAllDoctors`
1. **Что делает:** получить всех докторов
2. **Метод и URL:** `GET /user/GetAllDoctors`
3. **Авторизация:** Нет
4. **Пример ответа (value = GetDoctorDTO[]):**
```json
{
  "isSuccess": true,
  "value": [
    { "id": "guid", "fullName": "string", "email": "string" }
  ]
}
```

---

### 7.2 `GET /user/userInfo`
1. **Что делает:** получить информацию о пользователе
2. **Метод и URL:** `GET /user/userInfo?userId=guid`
3. **Авторизация:** Да — JWT
4. **Пример ответа (value = GetuserInfo):**
```json
{
  "isSuccess": true,
  "value": {
    "userId": "guid",
    "email": "string",
    "fullName": "string",
    "phoneNumber": "string"
  }
}
```
   { "isSuccess": true, "value": "guid" }
   }
   { "isSuccess": true, "value": true }


---

### 1.2 `POST /auth/login`
1. **Что делает:** вход пользователя (логин)
2. **Метод и URL:** `POST /auth/login`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "login": "string",
  "password": "string"
}
```
6. **Пример ответа (успех):**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** логин/пароль

---

### 1.3 `POST /auth/logout`
1. **Что делает:** выход пользователя (logout)
2. **Метод и URL:** `POST /auth/logout`
3. **Авторизация:** Да — **JWT**, UserId берется из JWT (`_tokenAccessor.GetUserId()`)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа (успех):**
```json
{ "isSuccess": true, "value": true }
```
7. **Сущности:** токен/refresh/logout-логика

---

### 1.4 `POST /auth/refresh`
1. **Что делает:** обновление токена (refresh)
2. **Метод и URL:** `POST /auth/refresh`
3. **Авторизация:** Да — **JWT**, UserId берется из JWT (`_tokenAccessor.GetUserId()`)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа (успех):**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** refresh token / новая авторизация

---

---

## 2) Doctor Schedule

База: `doctor/schedule`

### 2.1 `POST /doctor/schedule`
1. **Что делает:** создание расписания врача
2. **Метод и URL:** `POST /doctor/schedule`
3. **Авторизация:** Нет (по коду нет `[Authorize]`)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "doctorId": "guid",
  "dayOfWeek": 0,
  "startTime": "HH:mm:ss",
  "endTime": "HH:mm:ss",
  "address": "string"
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** dayOfWeek (int), время начала/конца (TimeOnly), адрес

---

### 2.2 `DELETE /doctor/schedule/{id}`
1. **Что делает:** удаление расписания врача
2. **Метод и URL:** `DELETE /doctor/schedule/{id}`
3. **Авторизация:** Нет (по коду нет `[Authorize]`)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "doctorId": "guid"
}
```
6. **Параметры маршрута:**
- `id: Guid`
7. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
8. **Сущности:** doctorId + id из URL

---

### 2.3 `GET /doctor/schedule`
1. **Что делает:** получение расписаний текущего врача
2. **Метод и URL:** `GET /doctor/schedule`
3. **Авторизация:** Да — **JWT**, UserId берется из JWT
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": [ ... ] }
```
7. **Сущности:** набор расписаний для doctor(UserId)

---

### 2.4 `PUT /doctor/schedule/update`
1. **Что делает:** обновление расписания
2. **Метод и URL:** `PUT /doctor/schedule/update`
3. **Авторизация:** Да — **JWT**
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "id": "guid",
  "doctorId": "guid?",
  "dayOfWeek": 1,
  "startTime": "HH:mm:ss?",
  "endTime": "HH:mm:ss?",
  "address": "string?"
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** поля обновления расписания (все опциональны кроме `id`)

---

---

## 3) Medicine

База: `medicine`

### 3.1 `GET /medicine`
1. **Что делает:** получение всех лекарств
2. **Метод и URL:** `GET /medicine`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа:**
```json
{
  "isSuccess": true,
  "value": [
    { "id": "guid", "name": "string", "dosage": 0, "rulesOfTaking": "string" }
  ]
}
```
7. **Сущности (из GetMedicineDTO):**
- id: Guid
- name: string
- dosage: double
- rulesOfTaking: string

---

### 3.2 `POST /medicine/create`
1. **Что делает:** создание лекарства
2. **Метод и URL:** `POST /medicine/create`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "name": "string",
  "dosage": 0,
  "rulesOfTaking": "string"
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** Name/Dosage/RulesOfTaking

---

### 3.3 `PUT /medicine/Update`
1. **Что делает:** обновление лекарства
2. **Метод и URL:** `PUT /medicine/Update`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "id": "guid",
  "name": "string?",
  "dosage": 0,
  "rulesOfTaking": "string?"
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** id — обязательный, остальные — опциональные

---

### 3.4 `DELETE /medicine/Delete`
1. **Что делает:** удаление лекарства
2. **Метод и URL:** `DELETE /medicine/Delete`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{ "id": "guid" }
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** id

---

---

## 4) Specialization

База: `specialization`

### 4.1 `GET /specialization`
1. **Что делает:** получение всех специализаций
2. **Метод и URL:** `GET /specialization`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа:**
```json
{
  "isSuccess": true,
  "value": [
    { "id": "guid", "name": "string", "slotTime": 0 }
  ]
}
```
7. **Сущности (GetSpecializationDTO):**
- slotTime: int

---

### 4.2 `POST /specialization/create`
1. **Что делает:** создание специализации
2. **Метод и URL:** `POST /specialization/create`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "name": "string",
  "slotTime": 0
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** slotTime (int)

---

### 4.3 `PUT /specialization/Update`
1. **Что делает:** обновление специализации
2. **Метод и URL:** `PUT /specialization/Update`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "id": "guid",
  "name": "string?",
  "slotTime": 0
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** id + изменения

---

### 4.4 `DELETE /specialization/Delete`
1. **Что делает:** удаление специализации
2. **Метод и URL:** `DELETE /specialization/Delete`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{ "id": "guid" }
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** id

---

---

## 5) Status

База: `status`

> В слотах статус возвращается как **строка `Status`**, вероятнее всего это `Status.Name`.
> Типовые значения (как в твоем примере):
> - Booked — записан
> - InProgress — прием идет
> - Completed — прием завершен
> - Cancelled — отменен

### 5.1 `GET /status`
1. **Что делает:** получение всех статусов
2. **Метод и URL:** `GET /status`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа:**
```json
{
  "isSuccess": true,
  "value": [
    { "id": "guid", "name": "Booked", "slotTime": 0 }
  ]
}
```
7. **Сущности (GetStatusDTO):** name (string), slotTime (int)

---

### 5.2 `POST /status/create`
1. **Что делает:** создание статуса
2. **Метод и URL:** `POST /status/create`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{ "name": "Booked" }
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** name

---

### 5.3 `PUT /status/Update`
1. **Что делает:** обновление статуса
2. **Метод и URL:** `PUT /status/Update`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{ "id": "guid", "name": "string?" }
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** id + name

---

### 5.4 `DELETE /status/Delete`
1. **Что делает:** удаление статуса
2. **Метод и URL:** `DELETE /status/Delete`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{ "id": "guid" }
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** id

---

---

## 6) Slots

База: `slots`

### 6.1 `POST /slots/generate`
1. **Что делает:** генерация слотов по врачу и диапазону дат
2. **Метод и URL:** `POST /slots/generate`
3. **Авторизация:** Да — **JWT** (атрибут `[Authorize]`)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "doctorId": "guid",
  "startDate": "YYYY-MM-DD",
  "endDate": "YYYY-MM-DD"
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** startDate/endDate (DateOnly)

---

### 6.2 `POST /slots/book`
1. **Что делает:** запись пациента на слот
2. **Метод и URL:** `POST /slots/book`
3. **Авторизация:** По коду используется проверка токена: **JWT**, UserId берется из JWT (`_tokenAccessor.GetUserId()`), хотя `[Authorize]` не указан
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{ "slotId": "guid" }
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** slotId

---

### 6.3 `POST /slots/medicine`
1. **Что делает:** добавление лекарства к слоту
2. **Метод и URL:** `POST /slots/medicine`
3. **Авторизация:** по атрибутам — Нет (нет `[Authorize]`)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "slotId": "guid",
  "medicineId": "guid"
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** slotId, medicineId

---

### 6.4 `PATCH /slots/status`
1. **Что делает:** смена статуса слота
2. **Метод и URL:** `PATCH /slots/status`
3. **Авторизация:** Нет (нет `[Authorize]`)
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "slotId": "guid",
  "statusId": "guid"
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности (statusId -> Status.Name):**
- Booked/InProgress/Completed/Cancelled (по name)

---

### 6.5 `GET /slots`
1. **Что делает:** получение слотов с фильтрацией и пагинацией
2. **Метод и URL:** `GET /slots`
3. **Авторизация:** Нет (нет `[Authorize]`)
4. **Параметры запроса:**
```txt
doctorId=guid?
specializationId=guid?
statusId=guid?
page=1
pageSize=20
```
- DoctorId: Guid?
- SpecializationId: Guid?
- StatusId: Guid?
- Page: int
- PageSize: int
5. **Тело запроса:** отсутствует
6. **Пример ответа:**
```json
{
  "isSuccess": true,
  "value": [
    {
      "id": "guid",
      "timeOfStart": "2026-06-20T10:00:00",
      "doctorId": "guid",
      "doctorName": "string",
      "specialization": "string",
      "status": "Booked"
    }
  ]
}
```
7. **Сущности (SlotResponseDTO):**
- status: string (обычно Status.Name)

---

### 6.6 `GET /slots/mySlots`
1. **Что делает:** получение слотов текущего пользователя
2. **Метод и URL:** `GET /slots/mySlots`
3. **Авторизация:** Да — **JWT**
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": [ { /* SlotResponseDTO */ } ] }
```

---

### 6.7 `DELETE /slots/delete`
1. **Что делает:** удаление слота
2. **Метод и URL:** `DELETE /slots/delete`
3. **Авторизация:** Да — **JWT**
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{ "slotId": "guid" }
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** slotId

---

### 6.8 `GET /slots/doctorsSlots`
1. **Что делает:** получение слотов врача
2. **Метод и URL:** `GET /slots/doctorsSlots`
3. **Авторизация:** Да — **JWT**, UserId берется из JWT
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": [ ... ] }
```

---

### 6.9 `PATCH /slots/conclusion`
1. **Что делает:** добавление/изменение заключения (OverAll) для слота
2. **Метод и URL:** `PATCH /slots/conclusion`
3. **Авторизация:** Да — **JWT**
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:**
```json
{
  "slotId": "guid",
  "overAll": "string"
}
```
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": ... }
```
7. **Сущности:** OverAll

---

---

## 7) User

База: `user`

### 7.1 `GET /user/GetAllDoctors`
1. **Что делает:** получение всех докторов
2. **Метод и URL:** `GET /user/GetAllDoctors`
3. **Авторизация:** Нет
4. **Параметры запроса:** отсутствуют
5. **Тело запроса:** отсутствует
6. **Пример ответа:**
```json
{ "isSuccess": true, "value": [ ... ] }
```
7. **Сущности:** DTO докторов определяется в сервисе

---

### 7.2 `GET /user/userInfo`
1. **Что делает:** получение информации о пользователе
2. **Метод и URL:** `GET /user/userInfo?userId=guid` (параметр `Guid userId` — без явного `[FromQuery]/[FromRoute]`, поэтому обычно это query)
3. **Авторизация:** Да — **JWT**
4. **Параметры запроса:**
- `userId: Guid`
5. **Тело запроса:** отсутствует
6. **Пример ответа (GetuserInfo):**
```json
{
  "isSuccess": true,
  "value": {
    "userId": "guid",
    "email": "string",
    "fullName": "string",
    "phoneNumber": "string"
  }
}
```
7. **Сущности (GetuserInfo):**
- userId: Guid
- email: string
- fullName: string
- phoneNumber: string
