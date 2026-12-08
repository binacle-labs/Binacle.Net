import {deserialize} from './vipaq-serializer.deserialize'
import {serialize} from './vipaq-serializer.serialize'

export default class ViPaqSerializer {
	static deserialize = deserialize;
	static serialize = serialize;
}
