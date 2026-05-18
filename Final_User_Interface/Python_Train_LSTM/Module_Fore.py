import sys
import numpy as np
from datetime import datetime, timedelta
from tensorflow.keras.models import Sequential, load_model
from tensorflow.keras.layers import LSTM, Dense
from tensorflow.keras.callbacks import EarlyStopping
from sklearn.preprocessing import MinMaxScaler
import os

# ===== Đường dẫn model =====
MODEL_PATHS = {
    "ph":   "ph_model.h5",
    "tds":  "tds_model.h5",
    "temp": "temp_model.h5"
}

# ===== Tạo model LSTM mới =====
def build_and_train(X, y):
    model = Sequential()
    model.add(LSTM(50, activation='relu', input_shape=(X.shape[1], X.shape[2])))
    model.add(Dense(1))
    model.compile(optimizer='adam', loss='mse')
    es = EarlyStopping(monitor="loss", patience=5, restore_best_weights=True)
    model.fit(X, y, epochs=50, verbose=0, callbacks=[es])
    return model

# ===== Load hoặc train mới =====
def load_or_train_model(model_path, X, y):
    try:
        model = load_model(model_path, compile=False)  # fix lỗi metric cũ
        print(f"Loaded model: {model_path}", file=sys.stderr)
    except Exception as e:
        print(f"Could not load {model_path}, training new model... {e}", file=sys.stderr)
        model = build_and_train(X, y)
        model.save(model_path)
    return model

# ===== Hàm dự đoán =====
def predict_next(values, timestamps, label):
    # Chọn file model tương ứng
    model_path = MODEL_PATHS[label]

    # Chuyển timestamps sang datetime
    # times = [datetime.strptime(t, "%d/%m/%Y %H:%M:%S") for t in timestamps]

    times = []
    for t in timestamps:
        try:
            times.append(datetime.strptime(t, "%Y-%m-%d %H:%M:%S"))
        except ValueError:
            try:
                times.append(datetime.strptime(t, "%Y/%m/%d %H:%M:%S"))
            except ValueError:
                times.append(datetime.strptime(t, "%d/%m/%Y %H:%M:%S"))


    # Scale dữ liệu
    scaler = MinMaxScaler(feature_range=(0, 1))
    values_scaled = scaler.fit_transform(np.array(values).reshape(-1, 1))

    # Chuẩn bị X, y
    seq_len = 10
    X, y = [], []
    for i in range(len(values_scaled) - seq_len):
        X.append(values_scaled[i:i+seq_len])
        y.append(values_scaled[i+seq_len])
    X, y = np.array(X), np.array(y)

    if len(X) == 0:
        return 0.0, ""

    # Load hoặc train
    model = load_or_train_model(model_path, X, y)

    # Dự đoán giá trị kế tiếp
    last_seq = values_scaled[-seq_len:].reshape(1, seq_len, 1)
    pred_scaled = model.predict(last_seq, verbose=0)
    pred_value = scaler.inverse_transform(pred_scaled)[0][0]

    # Dự đoán thời gian kế tiếp (theo khoảng cách giữa 2 timestamp cuối)
    delta = times[-1] - times[-2] if len(times) > 1 else timedelta(hours=1)
    next_time = times[-1] + delta

    return float(pred_value), next_time.strftime("%Y/%m/%d %H:%M:%S")

# ===== MAIN =====
def main():
    if len(sys.argv) < 2:
        print("Usage: python TestModule.py <values> | <timestamps> | <label>")
        sys.exit(1)

    args = " ".join(sys.argv[1:])
    try:
        float_part, time_part, label = args.split("|")
    except ValueError:
        print("Error: arguments must be '<values> | <timestamps> | <label>'")
        sys.exit(1)

    values = [float(v) for v in float_part.strip().split()]
    timestamps = [t.strip() for t in time_part.strip().split(";")]
    label = label.strip().lower()

    if label not in MODEL_PATHS:
        print("Error: label must be 'ph', 'tds' or 'temp'")
        sys.exit(1)

    pred, next_time = predict_next(values, timestamps, label)
    print(f"{pred},{next_time}")

if __name__ == "__main__":
    main()
